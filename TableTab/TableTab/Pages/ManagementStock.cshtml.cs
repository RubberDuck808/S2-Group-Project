using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MSSQL;
using TableTab.Models;
using TableTab.Services;
using DTO;
using Microsoft.AspNetCore.Authorization;
namespace TableTab.Pages
{
    [Authorize(Roles = "Admin")]
    public class ManagementStockModel : PageModel
    {
        private readonly CategoryItemQueryDb _categoryItemQueryDb;
        private readonly IConfiguration _configuration;
        private IngredientService  _ingredientService;
        //private readonly IWebHostEnvironment _hostingEnvironment;
        [BindProperty]
        public string ItemName { get; set; }

        [BindProperty]
        public int ItemQuantity { get; set; }
        public ManagementStockModel(IConfiguration configuration,IngredientService ingredientService)
        {
            _configuration = configuration;
            //_hostingEnvironment = hostingEnvironment;
            var connectionString = _configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string 'DefaultConnection' not found in configuration.");
            }
             _categoryItemQueryDb = new CategoryItemQueryDb(connectionString);
            _ingredientService = ingredientService;
        }
        public List<Ingredient> Ingredients { get; private set; }

        [BindProperty] public int EditId { get; set; }
        [BindProperty] public string EditName { get; set; }
        [BindProperty] public double EditQuantity { get; set; }
        [BindProperty]
        public int DeleteId { get; set; }

        public IActionResult OnPostDelete()
        {
            _ingredientService.DeleteIngredient(DeleteId);
            return RedirectToPage();
        }

        public IActionResult OnPostEditItem()
        {
            Ingredient ingredient = new Ingredient
            {
                Id = EditId,
                Name = EditName,
                Quantity = EditQuantity
            };

            _ingredientService.UpdateIngredient(ingredient);

            return RedirectToPage();
        }
        public async Task OnGetAsync(string searchTerm)
        {
            var allIngredients = _ingredientService.GetIngredients();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.ToLowerInvariant();
                Ingredients = allIngredients.Where(u =>
                    (u.Name != null && u.Name.ToLower().Contains(searchTerm))  
                ).ToList();
            }
            else
            {
                Ingredients = allIngredients;
            }
        }
        public IActionResult OnPostAddItem()
        {
            
            Console.WriteLine($"Received: {ItemName}, {ItemQuantity}");

            Ingredient ingredient = new Ingredient();
            ingredient.Name = ItemName;
            ingredient.Quantity = ItemQuantity;
            _ingredientService.AddIngredient(ingredient);

            return RedirectToPage(); 
        }
    }
}
