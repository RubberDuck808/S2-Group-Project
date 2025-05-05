// Pages/Index.cshtml.cs

using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using TableTab.Data;
using TableTab.Models;
using Microsoft.AspNetCore.Http; // Needed for HttpContext.Session
using Helpers; // <--- ADD THIS using directive for your custom extensions

namespace TableTab.Pages
{
    public class IndexModel : PageModel
    {
        private readonly DBHelper _dbHelper;
        private readonly ILogger<IndexModel> _logger;
        private const string BasketSessionKey = "Basket"; // Define a constant key

        public IndexModel(DBHelper dbHelper, ILogger<IndexModel> logger)
        {
            _dbHelper = dbHelper;
            _logger = logger;
        }

        public Table? TableData { get; private set; }
        public string? ErrorMessage { get; private set; }
        public string? CurrentQrCode { get; private set; }
        public int BasketItemCount { get; private set; }

        // --- OnGetAsync ---
        public async Task OnGetAsync([FromQuery] string? qr)
        {
            CurrentQrCode = qr;

            if (string.IsNullOrWhiteSpace(qr))
            {
                ErrorMessage = "Please provide a QR code value in the URL (e.g., /?qr=yourcode).";
                _logger.LogWarning("Index page loaded without a QR code query parameter.");
                //return RedirectToPage("/ManualCode");
            }

            // Load basket count from session using your custom Get<T> extension
            var currentBasket = HttpContext.Session.Get<List<BasketItemDTO>>(BasketSessionKey);
            BasketItemCount = currentBasket?.Count ?? 0;

            _logger.LogInformation("Attempting to load data for QR Code: {QrCode}", qr);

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
        public IActionResult OnPostAddToOrder(int itemId, string itemName, decimal itemPrice, int itemQuantity, string qr)
        {
            // 1. Get the current basket from Session using your custom Get<T> extension
            List<BasketItemDTO> currentBasket = HttpContext.Session.Get<List<BasketItemDTO>>(BasketSessionKey) ?? new List<BasketItemDTO>();

            // 2. Add the new item
            currentBasket.Add(new BasketItemDTO(itemId, itemName, itemPrice, itemQuantity));
            _logger.LogInformation("Added item '{ItemName}' to session basket. New count: {Count}", itemName, itemQuantity, currentBasket.Count);

            // 3. Save the updated basket back to Session using your custom Set<T> extension
            // This calls the Set<List<BasketItemDTO>> method in Helpers/SessionHelper.cs
            HttpContext.Session.Set(BasketSessionKey, currentBasket); // <--- This is the call using the custom extension

            // 4. Redirect back to the Index page for the *same QR code*
            //    No need to pass basketJson anymore!
            return RedirectToPage("./Index", new { qr }); // Redirect back to the menu page
        }
    } // End of IndexModel class
} // End of namespace