// Pages/Index.cshtml.cs

using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using TableTab.Data;
using TableTab.Models;
using Microsoft.AspNetCore.Http;
using TableTab.Services;
using Helpers;
using MSSQL;
using TableTab.Services;
using Microsoft.AspNetCore.Mvc.Rendering; 

namespace TableTab.Pages
{
    public class IndexModel : PageModel
    {
        private readonly DBHelper _dbHelper;
        private readonly IngredientManipulationQueries _IngredientManipulator;
        private readonly RestaurantService _serviceRestaurant;
        private readonly ILogger<IndexModel> _logger;
        private const string BasketSessionKey = "Basket";
<<<<<<< HEAD
        private readonly WhitelabelService _whitelabelService;
        public List<CategoryItem> Categories { get; private set; } = new List<CategoryItem>();

        public IndexModel(DBHelper dbHelper, ILogger<IndexModel> logger, RestaurantService restaurantDB,
                          IngredientManipulationQueries ingridientManipulator, WhitelabelService whitelabelService, CategoryItemQueryDb categoryDb)
=======

        public IndexModel(DBHelper dbHelper, ILogger<IndexModel> logger, RestaurantService restaurantDB, IngredientManipulationQueries ingridientManipulator)
>>>>>>> parent of cf49f8e (local changes before pull)
        {
            _dbHelper = dbHelper;
            _serviceRestaurant = restaurantDB;
            _logger = logger;
            _IngredientManipulator = ingridientManipulator;
<<<<<<< HEAD
            _whitelabelService = whitelabelService;
            _categoryDb = categoryDb;
=======
>>>>>>> parent of cf49f8e (local changes before pull)
        }


        [BindProperty]
        public int SelectedRestaurantId { get; set; }

        public Table? TableData { get; private set; }
        public string? ErrorMessage { get; private set; }
        public string? CurrentQrCode { get; private set; }
        public int BasketItemCount { get; private set; } 

        static public string Qr {  get; set; }

        // --- OnGetAsync ---
        public List<Restaurant> Restaurants { get; private set; }
        public List<Menu> Menus { get; private set; }

        public IEnumerable<SelectListItem> RestaurantsSelectList { get; private set; }

        public async Task OnGetAsync([FromQuery] string? qr)
        {
            CurrentQrCode = qr;
            Qr = qr;
            Restaurants = await _serviceRestaurant.GetRestaurantsAsync();

            var currentBasket = HttpContext.Session.Get<Order>(BasketSessionKey);
            // Assign to the property, not a local variable with the same name
            BasketItemCount = currentBasket != null && currentBasket.Items != null
                ? currentBasket.Items.Count
                : 0;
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
                ErrorMessage = "You are viewing a sample menu. QR code not detected.";
                return;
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
                    if (TableData.Restaurant?.Id > 0)
                    {
                        var theme = await _whitelabelService.GetThemeByRestaurantIdAsync(TableData.Restaurant.Id);
                        ViewData["Theme"] = theme;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching data for QR Code: {QrCode}", qr);
                ErrorMessage = "An error occurred while trying to retrieve table data. Please try again later.";
                TableData = null;
            }
        }

        public IActionResult OnPostAddToOrder(int itemId, string itemName, double itemPrice, int itemQuantity, string qr)
        {
            itemQuantity = 1;
            Order currentBasket = HttpContext.Session.Get<Order>(BasketSessionKey) ?? new Order();

            if (_IngredientManipulator.AreIngredientsInStockForItem(itemId))
            {
                for (int i = 0; i < itemQuantity; i++)
                {
                    currentBasket.AddItem(new Item(itemId, itemName, itemPrice));
                }

                _logger.LogInformation("Added {Quantity}x item '{ItemName}' to basket. Total items now: {Count}", itemQuantity, itemName, currentBasket.Items.Count);
                HttpContext.Session.Set(BasketSessionKey, currentBasket);

                return RedirectToPage("./Index", new { qr });
            }
            else
            {
                TempData["ErrorMessage"] = $"Sorry, not enough ingredients in stock for '{itemName}'!";
                return RedirectToPage("./Index", new { qr });
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (SelectedRestaurantId > 0)
            {
                // Load menus for the selected restaurant
                Menus = await _dbHelper.GetMenuDataByRestaurantId(SelectedRestaurantId);

                // Reload restaurants for the dropdown
                Restaurants = await _serviceRestaurant.GetRestaurantsAsync();
                RestaurantsSelectList = Restaurants.Select(r => new SelectListItem
                {
                    Value = r.Id.ToString(),
                    Text = r.Name
                });

                var theme = await _whitelabelService.GetThemeByRestaurantIdAsync(SelectedRestaurantId);
                ViewData["Theme"] = theme;
            }

            return Page();
        }
    }
}