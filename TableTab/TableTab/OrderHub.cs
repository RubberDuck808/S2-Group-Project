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
            _logger.LogInformation("SendOrder received for table {TableId} with {ItemCount} items.", tableId, items?.Count ?? 0);

            if (items == null || !items.Any())
            {
                _logger.LogWarning("SendOrder called with no items for table {TableId}.", tableId);
                await Clients.Caller.SendAsync("OrderError", "Cannot place an empty order.");
                return;
            }

            try
            {
                // --- User Handling (Example) ---
                int? appUserId = null;
                if (Context.User.Identity.IsAuthenticated)
                {
                    // This is a placeholder. You need a robust way to get the integer User ID.
                    // For example, if UserIdentifier is the string representation of the int User.Id:
                    if (int.TryParse(Context.UserIdentifier, out int parsedUserId))
                    {
                        appUserId = parsedUserId;
                        _logger.LogInformation("Order attempt by authenticated user. SignalR UserIdentifier parsed to int: {UserId}", appUserId);
                    }
                    else
                    {
                        // Or, you might look up the user by name/email claim if UserIdentifier is not the ID.
                        _logger.LogWarning("Authenticated user's SignalR UserIdentifier '{UserIdentifier}' could not be parsed to an int. Order will be anonymous or based on other logic.", Context.UserIdentifier);
                        // Example: var user = await _userManager.FindByNameAsync(Context.User.Identity.Name); if using ASP.NET Identity
                        // if (user != null) appUserId = user.Id;
                    }
                }
                else
                {
                    _logger.LogInformation("Order attempt by anonymous user.");
                }

                // --- Call OrderHelper to create the order ---
                // The OrderHelper now handles fetching table, parsing status, and creating the order in the DB.
                // We pass the string "PENDING" for the initial status.
                var (createdOrder, errorMessage) = await _orderHelper.CreateOrderAsync(tableId, items, "PENDING", appUserId);

                if (createdOrder == null)
                {
                    _logger.LogError("Failed to create order for table {TableId}. Error from OrderHelper: {ErrorMessage}", tableId, errorMessage);
                    await Clients.Caller.SendAsync("OrderError", errorMessage ?? "There was a problem creating your order.");
                    return;
                }

                // The createdOrder object from OrderHelper has its properties (like Id, OrderDate, TotalPrice, Status enum, and Items DTO list) populated.

                // --- Broadcast the new order to clients ---
                string receivedTimeIso = createdOrder.OrderDate.ToString("o"); // ISO 8601 format
                string statusStringForClient = createdOrder.Status.ToString(); // Get string representation of the enum

                // The createdOrder.Items is already List<BasketItemDTO> as populated by OrderHelper's CreateOrderAsync or GetOrderByIdAsync
                // The createdOrder.TotalPrice is also populated by OrderHelper

                _logger.LogInformation("Broadcasting ReceiveOrder: OrderId={OrderId}, TableId={TableId}, Status={Status}, TotalPrice={TotalPrice}, ItemCount={ItemCount}",
                    createdOrder.Id,
                    createdOrder.Table?.Id ?? tableId, // Use tableId from createdOrder if available
                    statusStringForClient,
                    createdOrder.TotalPrice,
                    createdOrder.Items?.Count ?? 0);

                await Clients.All.SendAsync("ReceiveOrder",
                    createdOrder.Id,
                    createdOrder.Table?.Id ?? tableId, // Use ID from the Table object on the order
                    createdOrder.Items, // The List<BasketItemDTO>
                    receivedTimeIso,
                    statusStringForClient,
                    createdOrder.TotalPrice); // TotalPrice from the created order

                _logger.LogInformation("Order {OrderId} for table {TableId} successfully created and broadcasted.", createdOrder.Id, createdOrder.Table?.Id ?? tableId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception in SendOrder for table {TableId}.", tableId);
                await Clients.Caller.SendAsync("OrderError", "An unexpected error occurred while placing your order.");
            }
        }

        public async Task UpdateOrderStatusOnServer(int orderId, string newStatusName) // e.g., "PREPARING", "DONE"
        {
            _logger.LogInformation("UpdateOrderStatusOnServer received for OrderID {OrderId} to status {NewStatusName}.", orderId, newStatusName);

            try
            {
                // OrderHelper.UpdateOrderStatusAsync now just validates if the statusName is a valid enum string.
                // It does not persist the status to dbo.Orders.
                bool isValidStatus = await _orderHelper.UpdateOrderStatusAsync(orderId, newStatusName);

                if (isValidStatus)
                {
                    // Since the status is not persisted in dbo.Orders,
                    // re-fetching the order via _orderHelper.GetOrderByIdAsync(orderId)
                    // will return it with a default status (e.g., PENDING).
                    // Therefore, for broadcasting, we use the newStatusName directly.

                    _logger.LogInformation("Status name '{NewStatusName}' is valid. Broadcasting OrderStatusUpdated for OrderID {OrderId}.", newStatusName, orderId);

                    // Optionally, you might want to fetch other order details if they could have changed
                    // or if the client needs more than just the ID and new status.
                    // For now, we'll send minimal info for the status update.
                    // var orderForBroadcast = await _orderHelper.GetOrderByIdAsync(orderId);
                    // if (orderForBroadcast == null) {
                    //    _logger.LogWarning("Could not retrieve order {OrderId} for broadcasting full update after status change.", orderId);
                    //    await Clients.Caller.SendAsync("OrderError", $"Order {orderId} not found for status update broadcast.");
                    //    return;
                    // }

                    await Clients.All.SendAsync("OrderStatusUpdated",
                        orderId,
                        newStatusName.ToUpper() // Send the validated status string (e.g., "DONE")
                                                // You might want to send other relevant info like table number, etc.
                                                // orderForBroadcast.Table?.TableNumber ?? "N/A",
                                                // orderForBroadcast.OrderDate.ToString("o")
                        );

                    _logger.LogInformation("Order {OrderId} status logically updated to {NewStatusName} and broadcasted.", orderId, newStatusName);
                }
                else
                {
                    _logger.LogWarning("Failed to update status for OrderID {OrderId}: Invalid status name '{NewStatusName}'.", orderId, newStatusName);
                    await Clients.Caller.SendAsync("OrderError", $"Invalid status '{newStatusName}'. Order status not updated.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception in UpdateOrderStatusOnServer for OrderID {OrderId}.", orderId);
                await Clients.Caller.SendAsync("OrderError", "An unexpected error occurred while updating order status.");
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
    }
}