// Pages/Index.cshtml.cs

using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using TableTab.Data;
using TableTab.Models;
using Microsoft.AspNetCore.Http;
using Helpers;

namespace TableTab.Pages
{
    public class IndexModel : PageModel
    {
        private readonly DBHelper _dbHelper;
        private readonly ILogger<IndexModel> _logger;
        private const string BasketSessionKey = "Basket";

        public IndexModel(DBHelper dbHelper, ILogger<IndexModel> logger)
        {
            _dbHelper = dbHelper;
            _logger = logger;
        }

        public Table? TableData { get; private set; }
        public string? ErrorMessage { get; private set; }
        public string? CurrentQrCode { get; private set; }
        public int BasketItemCount { get; private set; } // This is the property

        static public string Qr {  get; set; }

        // --- OnGetAsync ---
        public async Task OnGetAsync([FromQuery] string? qr)
        {
            CurrentQrCode = qr;
            Qr = qr;

            var currentBasket = HttpContext.Session.Get<Order>(BasketSessionKey);
            // Assign to the property, not a local variable with the same name
            BasketItemCount = currentBasket != null && currentBasket.Items != null
                ? currentBasket.Items.Count
                : 0;

            if (string.IsNullOrWhiteSpace(qr))
            {
                _logger.LogWarning("Index page loaded without a QR code query parameter.");
                ErrorMessage = "You are viewing a sample menu. QR code not detected.";
                return;
            }

            try
            {
                TableData = await _dbHelper.GetTableDataByQRCodeAsync(qr);

                if (TableData == null)
                {
                    ErrorMessage = $"No data found for the provided QR Code: {qr}";
                    _logger.LogWarning("No data found for QR Code: {QrCode}", qr);
                }
                else
                {
                    _logger.LogInformation("Successfully loaded data for Restaurant: {RestaurantName}, Table: {TableId}",
                        TableData.Restaurant?.Name ?? "N/A", TableData.Id);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching data for QR Code: {QrCode}", qr);
                ErrorMessage = "An error occurred while trying to retrieve table data. Please try again later.";
                TableData = null;
            }
        }

        // --- OnPostAddToOrder ---
        public IActionResult OnPostAddToOrder(int itemId, string itemName, double itemPrice, int itemQuantity, string qr)
        {
            // 1. Get the current basket (Order object) from Session
            Order currentBasket = HttpContext.Session.Get<Order>(BasketSessionKey) ?? new Order();

            // 2. Add the new item to the Order's Items list
            currentBasket.AddItem(new Item(itemId, itemName, itemPrice));
            _logger.LogInformation("Added item '{ItemName}' to session basket. New count: {Count}", itemName, currentBasket.Items.Count);

            // 3. Save the updated Order object back to Session
            HttpContext.Session.Set(BasketSessionKey, currentBasket);

            // 4. Redirect back to the Index page for the *same QR code*
            return RedirectToPage("./Index", new { qr });
        }
    }
}