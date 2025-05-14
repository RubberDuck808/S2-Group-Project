using DTO;
using TableTab.Models; // Your models namespace (for enum Status, Order, Table, User)
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
// using TableTab.Data; // Not needed if OrderHelper handles all data access
using Microsoft.Extensions.Logging; // For logging
using MSSQL; // Namespace where your OrderHelper class is defined

namespace TableTab // Your Hub's namespace
{
    public class OrderHub : Hub
    {
        private readonly OrderHelper _orderHelper; // Using the concrete OrderHelper class
        private readonly ILogger<OrderHub> _logger;

        public OrderHub(OrderHelper orderHelper, ILogger<OrderHub> logger)
        {
            _orderHelper = orderHelper;
            _logger = logger;
        }

        public async Task SendOrder(int tableId, List<BasketItemDTO> items)
        {
            try
            {
                Console.WriteLine("🔥 SendOrder invoked (safe version)");
                _logger.LogInformation("SendOrder invoked via SignalR");

                var (order, errorMessage) = await _orderHelper.CreateOrderAsync(tableId, items);

                if (order == null)
                {
                    _logger.LogWarning("❌ Failed to create order: {Message}", errorMessage);
                    await Clients.Caller.SendAsync("OrderError", errorMessage);
                    return;
                }

                await Clients.All.SendAsync("ReceiveOrder", order);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Exception in SendOrder");
                await Clients.Caller.SendAsync("OrderError", "An unexpected error occurred while placing the order.");
            }
        }






        public async Task UpdateOrderStatusOnServer(int orderId, string newStatusName)
        {
            _logger.LogInformation("🔄 Request to update Order #{OrderId} to status '{Status}' received.", orderId, newStatusName);

            try
            {
                bool updateSuccess = await _orderHelper.UpdateOrderStatusAsync(orderId, newStatusName);

                if (!updateSuccess)
                {
                    _logger.LogWarning("❌ Status update for Order #{OrderId} failed. Invalid status or order not found.", orderId);
                    await Clients.Caller.SendAsync("OrderError", $"Failed to update order #{orderId} to status '{newStatusName}'.");
                    return;
                }

                await Clients.All.SendAsync("OrderStatusUpdated", orderId, newStatusName.ToUpper());

                _logger.LogInformation("✅ Order #{OrderId} status updated to '{Status}' and broadcasted.", orderId, newStatusName.ToUpper());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Exception while updating order status for Order #{OrderId}.", orderId);
                await Clients.Caller.SendAsync("OrderError", "An unexpected error occurred while updating order status.");
            }
        }

        public async Task AdvanceOrderStatus(int orderId)
        {
            try
            {
                var order = await _orderHelper.GetOrderByIdAsync(orderId);
                if (order == null)
                {
                    _logger.LogWarning("AdvanceOrderStatus: Order #{OrderId} not found.", orderId);
                    await Clients.Caller.SendAsync("OrderError", $"Order #{orderId} not found.");
                    return;
                }

                var current = order.Status;
                TableTab.Models.Status nextStatus;

                switch (current)
                {
                    case TableTab.Models.Status.PENDING:
                        nextStatus = TableTab.Models.Status.PREPARING;
                        break;
                    case TableTab.Models.Status.PREPARING:
                        nextStatus = TableTab.Models.Status.DONE;
                        break;
                    case TableTab.Models.Status.DONE:
                        nextStatus = TableTab.Models.Status.SERVED;
                        break;
                    case TableTab.Models.Status.SERVED:
                        _logger.LogInformation("Order #{OrderId} already served. No further status advance.", orderId);
                        await Clients.Caller.SendAsync("OrderError", $"Order #{orderId} is already served.");
                        return;
                    default:
                        _logger.LogWarning("Unrecognized status for Order #{OrderId}: {Status}", orderId, current);
                        await Clients.Caller.SendAsync("OrderError", $"Unrecognized status '{current}' on order #{orderId}.");
                        return;
                }

                bool updated = await _orderHelper.UpdateOrderStatusAsync(orderId, nextStatus.ToString());

                if (updated)
                {
                    _logger.LogInformation("Order #{OrderId} advanced from {OldStatus} to {NewStatus}.", orderId, current, nextStatus);
                    await Clients.All.SendAsync("OrderStatusUpdated", orderId, nextStatus.ToString());
                }
                else
                {
                    _logger.LogWarning("Failed to advance status for Order #{OrderId}.", orderId);
                    await Clients.Caller.SendAsync("OrderError", $"Failed to update order #{orderId}.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while advancing order status for Order #{OrderId}.", orderId);
                await Clients.Caller.SendAsync("OrderError", "An error occurred while updating the order status.");
            }
        }



        public async Task CompleteOrderOnServer(int orderId)
        {
            // Pass the string representation of your "Done" status enum member
            await UpdateOrderStatusOnServer(orderId, TableTab.Models.Status.DONE.ToString());
        }

        // Example: A client (like kitchen display) might call this
        public async Task MarkOrderAsPreparing(int orderId)
        {
            await UpdateOrderStatusOnServer(orderId, TableTab.Models.Status.PREPARING.ToString());
        }

        public async Task ServeOrder(int orderId)
        {
            await UpdateOrderStatusOnServer(orderId, TableTab.Models.Status.SERVED.ToString());
        }

    }
}