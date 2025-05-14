using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;
using DTO;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Helpers;
using TableTab;
using Microsoft.AspNetCore.SignalR;
using MSSQL; // For OrderHelper
using Microsoft.Data.SqlClient;


namespace TableTab.Pages
{
    [IgnoreAntiforgeryToken]
    public class BasketModel : PageModel
    {
        private readonly ILogger<BasketModel> _logger;
        private readonly OrderHelper _orderHelper;
        private readonly IHubContext<OrderHub> _hubContext;

        private const string BasketSessionKey = "Basket";
        private readonly IConfiguration _configuration;

        // private const string KitchenSessionKey = "KitchenOrder"; // Old logic

        public BasketModel(
        ILogger<BasketModel> logger,
        OrderHelper orderHelper,
        IHubContext<OrderHub> hubContext,
        IConfiguration configuration) // ← add this
        {
            _logger = logger;
            _orderHelper = orderHelper;
            _hubContext = hubContext;
            _configuration = configuration; // ← store it
        }

        public List<BasketItemDTO> BasketItems { get; set; } = new List<BasketItemDTO>();
        public decimal Total { get; set; }
        public string? CurrentQrCode { get; private set; }

        public void OnGet([FromQuery] string? qr)
        {
            CurrentQrCode = qr;

            var basket = HttpContext.Session.Get<List<BasketItemDTO>>(BasketSessionKey);

            if (basket == null)
            {
                _logger.LogWarning("⚠️ No basket found in session.");
                BasketItems = new List<BasketItemDTO>();
            }
            else
            {
                _logger.LogInformation("Basket loaded from session with {Count} items.", basket.Count);
                foreach (var item in basket)
                {
                    item.ItemQuantity = item.ItemQuantity < 1 ? 1 : item.ItemQuantity;

                    _logger.LogInformation("{Quantity} × {ItemName} @ {ItemPrice}", item.ItemQuantity, item.ItemName, item.ItemPrice);
                }
                BasketItems = basket;
            }

            Total = BasketItems.Sum(item => item.ItemPrice * item.ItemQuantity);
            _logger.LogInformation("Basket page loaded for QR '{QrCode}'. Found {Count} items.", qr, BasketItems.Count);
        }




        public async Task<IActionResult> OnPost(string? qr)
        {
            _logger.LogInformation("🚀 Order POST handler hit. Starting order processing...");

            var orderItems = HttpContext.Session.Get<List<BasketItemDTO>>(BasketSessionKey) ?? new List<BasketItemDTO>();

            if (!orderItems.Any())
            {
                _logger.LogWarning("❌ Order failed: Basket was empty.");
                TempData["OrderMessage"] = "Cannot place an empty order.";
                return RedirectToPage(new { qr });
            }

            _logger.LogInformation("📦 Basket contains {Count} items. Proceeding to order.", orderItems.Count);
            _logger.LogInformation("🔍 QR Code: {QrCode}", qr);

            int tableId = GetTableIdFromSessionOrQr(qr);
            var (order, errorMessage) = await _orderHelper.CreateOrderAsync(tableId, orderItems);

            if (order == null)
            {
                _logger.LogWarning("❌ Order failed: Could not create order in DB. Reason: {Message}", errorMessage);
                TempData["OrderMessage"] = $"Could not place order: {errorMessage}";
                return RedirectToPage(new { qr });
            }

            await _hubContext.Clients.All.SendAsync("ReceiveOrder", order);
            _logger.LogInformation("✅ Order successfully placed and broadcasted. Order ID: {OrderId}", order.Id);

            HttpContext.Session.Remove(BasketSessionKey);
            _logger.LogInformation("🧹 Basket cleared from session after successful order.");

            TempData["OrderSuccess"] = "Your order has been placed and is being prepared!";
            return RedirectToPage(new { qr });
        }



        public IActionResult OnPostClearBasket([FromQuery] string? qr)
        {
            HttpContext.Session.Remove(BasketSessionKey);
            _logger.LogInformation("Basket cleared via ClearBasket button for QR '{QrCode}'.", qr);
            TempData["OrderMessage"] = "Your basket has been cleared.";

            /*
            ❌ OLD SESSION LOGIC:
            var orderItems = HttpContext.Session.Get<List<BasketItemDTO>>(BasketSessionKey) ?? new List<BasketItemDTO>();
            List<List<BasketItemDTO>> baskets = HttpContext.Session.Get<List<List<BasketItemDTO>>>(KitchenSessionKey) ?? new List<List<BasketItemDTO>>();
            baskets.Add(orderItems);
            HttpContext.Session.Set(KitchenSessionKey, baskets);
            */

            return RedirectToPage(new { qr });
        }

        

        public async Task<IActionResult> OnPostSyncBasketAsync()
        {
            using var reader = new StreamReader(Request.Body);
            var body = await reader.ReadToEndAsync();


            var items = System.Text.Json.JsonSerializer.Deserialize<List<BasketItemDTO>>(
                body,
                new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );


            if (items != null)
            {
                HttpContext.Session.Set("Basket", items);
                _logger.LogInformation("Basket synced from localStorage to session with {Count} items.", items.Count);
            }

            return new JsonResult(new { success = true });
        }


        private int GetTableIdFromSessionOrQr(string? qr)
        {
            if (string.IsNullOrWhiteSpace(qr))
            {
                _logger.LogWarning("QR value is null or empty.");
                return 0;
            }

            try
            {
                using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                connection.Open();

                // ✅ Match using unique_id_UUID (UUID from QR code)
                using var command = new SqlCommand("SELECT id FROM Tables WHERE unique_id_UUID = @Uuid", connection);
                command.Parameters.AddWithValue("@Uuid", qr);

                var result = command.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resolving table ID for qr='{qr}'");
                return 0;
            }
        }


    }
}
