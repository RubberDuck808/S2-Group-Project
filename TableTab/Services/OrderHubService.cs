using DTO;
using TableTab.Models; // Your models namespace (for enum Status, Order, Table, User)
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
// using TableTab.Data; // Not needed if OrderHelper handles all data access
using Microsoft.Extensions.Logging; // For logging
using MSSQL;
using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Concurrent;
// using Ta; // Namespace where your OrderHelper class is defined
namespace TableTab.Services // Your Hub's namespace
{
    public class OrderHubService : Hub
    {
        private readonly ILogger<OrderHubService> _logger;
        private static readonly ConcurrentDictionary<string, bool> _connectedClients = new ConcurrentDictionary<string, bool>();
        List<Order> _orders = new List<Order>();

        public OrderHubService(ILogger<OrderHubService> logger)
        {
            _logger = logger;
        
        }

        public void AddOrder(Order order)
        {
            _orders.Add(order);
        }

        public async Task SendOrderToKitchen(IHubContext<OrderHubService> _context, Order order)
        {
            try
            {
                if (_context?.Clients?.All == null)
                {
                    _logger.LogWarning("OrderHubService.SendOrderToKitchen: Clients.All is null.");
                    return;
                }

                _logger.LogInformation("New order received: ID {OrderId} from Table {TableNumber}", order.Id, order.Table?.TableNumber);

                var orderId = order.Id.ToString();
                var tableIdentifier = order.Table?.TableNumber ?? "N/A";

                var itemsForClient = order.Items
                    .GroupBy(i => new { i.Id, i.Name })
                    .Select(g => new
                    {
                        itemName = g.Key.Name,
                        itemQuantity = g.Count()
                    }).ToList();

                var receivedTimeIso = order.OrderDate.ToString("o");
                var statusString = order.Status.ToString();

                await _context.Clients.All.SendAsync("ReceiveOrder",
                    orderId,
                    tableIdentifier,
                    itemsForClient,
                    receivedTimeIso,
                    statusString);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in SendOrderToKitchen while broadcasting order {OrderId}", order.Id);
            }
        }


        public async Task CompleteOrderOnServer(string orderId)
        {
            _logger.LogInformation($"Kitchen marked order {orderId} as complete.");
            await Clients.All.SendAsync("OrderWasCompleted", orderId);
        }

        public override async Task OnConnectedAsync()
        {
            _logger.LogInformation("Client connected: {ConnectionId}", Context.ConnectionId);
            _connectedClients.TryAdd(Context.ConnectionId, true);
            _logger.LogInformation("Clients connected: {_connectedClients.Count}", _connectedClients.Count);

            await base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception? exception)
        {
            _logger.LogInformation("Client disconnected: {ConnectionId}", Context.ConnectionId);
            return base.OnDisconnectedAsync(exception);
        }
    }
}