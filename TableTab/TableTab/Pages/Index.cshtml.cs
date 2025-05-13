// Pages/Index.cshtml.cs

using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using TableTab.Data;
using TableTab.Models;
using Microsoft.AspNetCore.Http; // Needed for HttpContext.Session
using Helpers;
using MSSQL;
using TableTab.Services;
using Microsoft.AspNetCore.Mvc.Rendering; // <--- ADD THIS using directive for your custom extensions

namespace TableTab.Pages
{
    public class IndexModel : PageModel
    {
        private readonly DBHelper _dbHelper;
        private readonly RestaurantService _serviceRestaurant;
        private readonly ILogger<IndexModel> _logger;
        private const string BasketSessionKey = "Basket";

        public IndexModel(DBHelper dbHelper, ILogger<IndexModel> logger, RestaurantService restaurantDB)
        {
            _dbHelper = dbHelper;
            _serviceRestaurant = restaurantDB;
            _logger = logger;
        }

        [BindProperty]
        public int SelectedRestaurantId { get; set; }

        public Table? TableData { get; private set; }
        public string? ErrorMessage { get; private set; }
        public string? CurrentQrCode { get; private set; }
        public int BasketItemCount { get; private set; }

        public List<Restaurant> Restaurants { get; private set; }
        public List<Menu> Menus { get; private set; }

        public IEnumerable<SelectListItem> RestaurantsSelectList { get; private set; }

        public async Task OnGetAsync([FromQuery] string? qr)
        {
            CurrentQrCode = qr;
            Restaurants = await _serviceRestaurant.GetRestaurantsAsync();

            // Initialize the select list
            RestaurantsSelectList = Restaurants.Select(r => new SelectListItem
            {
                Value = r.Id.ToString(),
                Text = r.Name
            });

            if (string.IsNullOrWhiteSpace(qr))
            {
                ErrorMessage = "Please provide a QR code value in the URL (e.g., /?qr=yourcode).";
                _logger.LogWarning("Index page loaded without a QR code query parameter.");
            }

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
        public async Task<IActionResult> OnPostAddToOrder(int itemId, string itemName, decimal itemPrice, int itemQuantity, string qr)
        {
            if (string.IsNullOrEmpty(qr))
            {
                _logger.LogWarning("Attempt to add item without QR code. Access denied.");
                return RedirectToPage("./Index", new { error = "Missing QR code" });
            }

            // 1. Get current basket from session
            List<BasketItemDTO> currentBasket = HttpContext.Session.Get<List<BasketItemDTO>>(BasketSessionKey) ?? new List<BasketItemDTO>();

            // 2. Add item
            currentBasket.Add(new BasketItemDTO(itemId, itemName, itemPrice, itemQuantity));
            _logger.LogInformation("Added item '{ItemName}' to session basket. New count: {Count}", itemName, itemQuantity, currentBasket.Count);

            // 3. Save basket
            HttpContext.Session.Set(BasketSessionKey, currentBasket);

            // 4. Redirect back with QR
            return RedirectToPage("./Index", new { qr });

        }


        public async Task<IActionResult> OnPostAsync()
        {
            // Get the list of restaurants again for the select list
            Restaurants = await _serviceRestaurant.GetRestaurantsAsync();
            RestaurantsSelectList = Restaurants.Select(r => new SelectListItem
            {
                Value = r.Id.ToString(),
                Text = r.Name
            });

            if (SelectedRestaurantId > 0)
            {
                Menus = await _dbHelper.GetMenuDataByRestaurantId(SelectedRestaurantId);
            }

            return Page();
        }
    }
}