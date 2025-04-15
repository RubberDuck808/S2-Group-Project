using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using TableTab.Data;
using TableTab.Models;

namespace TableTab.Pages
{
    public class IndexModel : PageModel
    {
        private readonly DBHelper _dbHelper;
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(DBHelper dbHelper, ILogger<IndexModel> logger)
        {
            _dbHelper = dbHelper;
            _logger = logger;
        }

        public Table? TableData { get; private set; }
        public string? ErrorMessage { get; private set; }

        public async Task<IActionResult> OnGetAsync([FromQuery] string? qr)
        {
            if (string.IsNullOrWhiteSpace(qr))
            {
                ErrorMessage = "Please provide a QR code value in the URL (e.g., /?qr=yourcode).";
                _logger.LogWarning("Index page loaded without a QR code query parameter.");
                return RedirectToPage("/ManualCode");
            }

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

            return Page();
        }


        // OnPost is not used in this scenario (data loaded on GET)
        // You can leave it empty or remove it if you don't need POST handling
        public IActionResult OnPostAddToOrder(int itemId, string itemName, double itemPrice, string qr)
        {
            List<BasketItemDTO> basketItems = new();
            basketItems.Add(new BasketItemDTO(itemId, itemName, itemPrice));

            // Redirect back to the same page, preserving the query string
            return RedirectToPage("./Index", new { qr });
        }
    }

}
