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
            try
            {
                _ingredientService.DeleteIngredient(DeleteId);
                TempData["SuccessMessage"] = "Ingredient deleted successfully.";
                return RedirectToPage();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while deleting the ingredient.");
                return Page();
            }
        }
        public IActionResult OnPostEditItem()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(EditName) || EditQuantity < 0)
                {
                    ModelState.AddModelError(string.Empty, "Invalid name or quantity.");
                    return Page();
                }

                Ingredient ingredient = new Ingredient
                {
                    Id = EditId,
                    Name = EditName,
                    Quantity = EditQuantity
                };

                _ingredientService.UpdateIngredient(ingredient);
                TempData["SuccessMessage"] = "Ingredient updated successfully.";

                return RedirectToPage();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while updating the ingredient.");
                return Page();
            }
        }
        public async Task OnGetAsync(string searchTerm = null)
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
            try
            {
                if (string.IsNullOrWhiteSpace(ItemName) || ItemQuantity < 0)
                {
                    ModelState.AddModelError(string.Empty, "Invalid item name or quantity.");
                    return Page();
                }

                Ingredient ingredient = new Ingredient
                {
                    Name = ItemName,
                    Quantity = ItemQuantity
                };

                _ingredientService.AddIngredient(ingredient);

                TempData["SuccessMessage"] = "Ingredient added successfully.";
                return RedirectToPage();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while adding the ingredient.");
                return Page();
            }
        }


    }
}
