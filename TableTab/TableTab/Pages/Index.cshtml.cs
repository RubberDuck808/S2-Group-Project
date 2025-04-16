using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using TableTab.Data;
using TableTab.Models;

namespace TableTab.Pages
{
    public class IndexModel : PageModel
    {
        private readonly DBHelper _dbHelper;
        private readonly ILogger<IndexModel> _logger;

        // Constructor to receive DBHelper via Dependency Injection
        public IndexModel(DBHelper dbHelper, ILogger<IndexModel> logger)
        {
            _dbHelper = dbHelper;
            _logger = logger;
        }

        public Table? TableData { get; private set; }
        public string? ErrorMessage { get; private set; }


        public async Task OnGetAsync([FromQuery] string? qr)
        {
            if (string.IsNullOrWhiteSpace(qr))
            {
                // Option 1: Show a message asking for a QR code
                ErrorMessage = "Please provide a QR code value in the URL (e.g., /?qr=yourcode).";
                _logger.LogWarning("Index page loaded without a QR code query parameter.");
                return; // Stop processing if no QR code is provided
            }

            _logger.LogInformation("Attempting to load data for QR Code: {QrCode}", qr);

            try
            {
                // Call your async DBHelper method using the qr code from the query string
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
                // Log the detailed exception
                _logger.LogError(ex, "An error occurred while fetching data for QR Code: {QrCode}", qr);
                // Set a user-friendly error message
                ErrorMessage = "An error occurred while trying to retrieve table data. Please check the logs or try again later.";
                TableData = null; // Ensure data is null if an error occurred
            }
        }

        // OnPost is not used in this scenario (data loaded on GET)
        // You can leave it empty or remove it if you don't need POST handling
        // public void OnPost()
        // {
        // }
    }

}
