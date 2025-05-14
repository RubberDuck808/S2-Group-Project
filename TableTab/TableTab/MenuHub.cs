// Hubs/MenuHub.cs
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;
using TableTab.Models; // Assuming Item model is here
using DTO; // Use your DTO namespace if sending DTOs

namespace TableTab.Hubs
{
    public class MenuHub : Hub
    {
        // Method the server can call to send an update to ALL connected clients
        // We send the newly added ItemDTO so the client can render it
        public async Task SendNewMenuItem(ItemDTO newItem)
        {
            // "ReceiveMenuItem" is the JS function clients will listen for
            await Clients.All.SendAsync("ReceiveMenuItem", newItem);
        }

        // Optional: Method for clients to join groups (e.g., by restaurant)
        // public async Task JoinRestaurantGroup(string restaurantId)
        // {
        //     await Groups.AddToGroupAsync(Context.ConnectionId, restaurantId);
        //     // You could optionally send a confirmation back to the caller
        // }

        // Optional: Override OnConnected/OnDisconnected for logging or group management
        public override async Task OnConnectedAsync()
        {
            // Log connection, maybe add to a default group?
            // Example: await Groups.AddToGroupAsync(Context.ConnectionId, "PublicMenuWatchers");
            Console.WriteLine($"Client connected: {Context.ConnectionId}");
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            Console.WriteLine($"Client disconnected: {Context.ConnectionId}");
            // Optional: Handle group removal if using groups
            await base.OnDisconnectedAsync(exception);
        }
    }
}