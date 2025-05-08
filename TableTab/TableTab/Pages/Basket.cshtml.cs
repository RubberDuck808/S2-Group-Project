// Pages/Basket.cshtml.cs

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;
using DTO;
using System.Text.Json;
using Microsoft.AspNetCore.Http; // Needed for HttpContext.Session
using Helpers; // <--- ADD THIS using directive for your custom extensions

namespace TableTab.Pages
{
    public class BasketModel : PageModel
    {
        private readonly ILogger<BasketModel> _logger;
        private const string BasketSessionKey = "Basket"; // Use the same key
        private const string KitchenSessionKey = "KitchenOrder"; // Define a constant key

        public BasketModel(ILogger<BasketModel> logger)
        {
            _logger = logger;
        }

        public List<BasketItemDTO> BasketItems { get; set; } = new List<BasketItemDTO>();
        public decimal Total { get; set; }
        public string? CurrentQrCode { get; private set; }

        // --- OnGet ---
        public void OnGet([FromQuery] string? qr)
        {
            CurrentQrCode = qr;

            // Load basket from session using your custom Get<T> extension
            BasketItems = HttpContext.Session.Get<List<BasketItemDTO>>(BasketSessionKey) ?? new List<BasketItemDTO>();
            _logger.LogInformation("Basket page loaded for QR '{QrCode}'. Found {Count} items in session.", qr, BasketItems.Count);

            // Calculate total
            Total = BasketItems.Sum(item => item.ItemPrice);

            // Handle TableNumber if needed (fetch via qr or pass as parameter)
        }

        // --- OnPost (Order Now) ---
        public IActionResult OnPost([FromQuery] string? qr)
            {
            // Retrieve the final basket from session using your custom Get<T> extension
            var orderItems = HttpContext.Session.Get<List<BasketItemDTO>>(BasketSessionKey) ?? new List<BasketItemDTO>();

            if (!orderItems.Any())
            {
                TempData["OrderMessage"] = "Cannot place an empty order.";
                return RedirectToPage(new { qr });
            }

            _logger.LogInformation("Placing order for QR '{QrCode}' with {Count} items.", qr, orderItems.Count);

            // TODO: Process the order (save to DB, etc.)
            // Example: await _orderService.PlaceOrderAsync(qr, orderItems);

            // Clear the basket using the built-in ISession.Remove
            HttpContext.Session.Remove(BasketSessionKey);
            _logger.LogInformation("Basket cleared for session after placing order.");

            List<List<BasketItemDTO>> baskets = HttpContext.Session.Get<List<List<BasketItemDTO>>>(KitchenSessionKey) ?? new List<List<BasketItemDTO>>();

            baskets.Add(orderItems);

            HttpContext.Session.Set(KitchenSessionKey, baskets); // <--- This is the call using the custom extension


            TempData["OrderSuccess"] = "Your order has been placed and is being prepared!";
            return RedirectToPage(new { qr });
        }

        // --- OnPostClearBasket ---
        public IActionResult OnPostClearBasket([FromQuery] string? qr)
        {
            var orderItems = HttpContext.Session.Get<List<BasketItemDTO>>(BasketSessionKey) ?? new List<BasketItemDTO>();

            // Clear the basket using the built-in ISession.Remove
            HttpContext.Session.Remove(BasketSessionKey);
            _logger.LogInformation("Basket cleared via ClearBasket button for QR '{QrCode}'.", qr);
            TempData["OrderMessage"] = "Your basket has been cleared.";
            // <--- This is the call using the custom extension
            //BasketItems = HttpContext.Session.Get<List<BasketItemDTO>>(KitchenSessionKey) ?? new List<BasketItemDTO>();

            List<List<BasketItemDTO>> baskets = HttpContext.Session.Get<List<List<BasketItemDTO>>>(KitchenSessionKey) ?? new List<List<BasketItemDTO>>();
            baskets.Add(orderItems);
            HttpContext.Session.Set(KitchenSessionKey, baskets); // <--- This is the call using the custom extension

            return RedirectToPage(new { qr });
        }
    }
}
