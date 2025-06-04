using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using TableTab.Services;
using TableTab.ViewModels;
using Microsoft.AspNetCore.Authorization;
using TableTab.Models;
using MSSQL;
using System.Security.Claims;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using Models.MenuItem_Models;
// Remove this if Models.MenuItem_Models is not where AddMenuItemResult, etc. are defined.
// using Models.MenuItem_Models; // This was potentially problematic if AddMenuItemResult is in TableTab.ViewModels or another specific DTO namespace

namespace TableTab.Pages
{
    [Authorize(Roles = "Admin")]
    public class ManageMenuItemsModel : PageModel
    {
        private readonly MenuItemService _menuItemService;
        private readonly ImageFileService _imageFileService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly ILogger<ManageMenuItemsModel> _logger;
        private readonly IngredientQueryDB _ingredientQueryDB; // For searching available ingredients
        private readonly RestaurantDB _restaurantDB;
        private readonly ItemIngredientQueryDB _itemIngredientQueryDB; // For item-ingredient associations

        // Property to hold the list of menu items for display
        public List<EditMenuItemViewModel> AllMenuItems { get; private set; } = new List<EditMenuItemViewModel>();

        [BindProperty]
        public AddMenuItemViewModel AddModel { get; set; }
        [BindProperty]
        public EditMenuItemViewModel EditModel { get; set; } // For the edit modal

        // Properties for dropdowns
        public SelectList MenusSelectList { get; set; } = default!;
        public SelectList CategorySelectList { get; set; } = default!; // Corrected from CategoriesSelectList

        // Properties for file uploads
        [BindProperty]
        public IFormFile? AddUploadedImage { get; set; }
        [BindProperty]
        public IFormFile? EditUploadedImage { get; set; }

        [BindProperty]
        public int ItemToRemoveId { get; set; } // For removing an item

        public static readonly List<string> AvailableAllergens = new() { "Milk", "Eggs", "Fish", "Peanuts", "Wheat", "Soybeans" };


        public ManageMenuItemsModel(
            MenuItemService menuItemService,
            ImageFileService imageFileService,
            IWebHostEnvironment hostingEnvironment,
            ILogger<ManageMenuItemsModel> logger,
            IngredientQueryDB ingredientQueryDB,
            ItemIngredientQueryDB itemIngredientQueryDB,
            RestaurantDB restaurantDB)
        {
            _menuItemService = menuItemService ?? throw new ArgumentNullException(nameof(menuItemService));
            _imageFileService = imageFileService ?? throw new ArgumentNullException(nameof(imageFileService));
            _hostingEnvironment = hostingEnvironment ?? throw new ArgumentNullException(nameof(hostingEnvironment));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _ingredientQueryDB = ingredientQueryDB ?? throw new ArgumentNullException(nameof(ingredientQueryDB));
            _itemIngredientQueryDB = itemIngredientQueryDB ?? throw new ArgumentNullException(nameof(itemIngredientQueryDB));
            _restaurantDB = restaurantDB ?? throw new ArgumentNullException(nameof(restaurantDB));

            AddModel = new AddMenuItemViewModel();
            EditModel = new EditMenuItemViewModel(); // Initialize EditModel
        }


        public async Task OnGetAsync(int? editId) // editId is for pre-populating the edit modal if linked directly
        {
            await PopulateSelectListsAsync(null, null); // Populate dropdowns for Add/Edit modals

            // Fetch all menu items for display in the table
            // This method should now populate AssociatedIngredients within each EditMenuItemViewModel
            AllMenuItems = await _menuItemService.GetMenuItemsAsync();

            if (editId.HasValue && editId.Value > 0)
            {
                // If an editId is provided (e.g., linking directly to edit a specific item),
                // fetch its details to pre-populate EditModel.
                // The main edit modal opening is handled by JS via OnGetItemDetailsAsync.
                var itemToEdit = await _menuItemService.GetMenuItemForEditAsync(editId.Value);
                if (itemToEdit != null)
                {
                    EditModel = itemToEdit; // Pre-populate EditModel
                    // Re-populate select lists with current item's values selected
                    await PopulateSelectListsAsync(EditModel.MenuId, EditModel.CategoryId);
                }
                else
                {
                    _logger.LogWarning("OnGetAsync: Menu item with ID {EditId} not found for editing.", editId.Value);
                }
            }
        }

        private async Task PopulateSelectListsAsync(int? selectedMenuId, int? selectedCategoryId)
        {
            var menus = await _menuItemService.GetMenusForSelectListAsync();
            var categoriesFromService = await _menuItemService.GetCategoriesForSelectListAsync(); // This was List<Menu>, adjust if it's List<CategoryItem>

            MenusSelectList = new SelectList(menus, "Id", "Name", selectedMenuId);
            // If categoriesFromService is List<Menu> and you need List<CategoryItem> for CategorySelectList,
            // you might need a mapping or change the service method.
            // Assuming it's compatible or you adjust the service:
            CategorySelectList = new SelectList(categoriesFromService, "Id", "Name", selectedCategoryId);
        }

        public async Task<IActionResult> OnPostAddAsync()
        {
            await PopulateSelectListsAsync(AddModel.MenuId, AddModel.CategoryId);

            

            string? relativeImagePath = null;
            if (AddUploadedImage != null && AddUploadedImage.Length > 0)
            {
                using (var imageStream = AddUploadedImage.OpenReadStream())
                {
                    var imageResult = await _imageFileService.SaveImageAsync(
                        imageStream, AddUploadedImage.FileName, _hostingEnvironment.WebRootPath);
                    if (!imageResult.Success)
                    {
                        ModelState.AddModelError("AddUploadedImage", imageResult.ErrorMessage ?? "Error saving image.");
                        return Page();
                    }
                    relativeImagePath = imageResult.RelativePath;
                }
            }

            // 1. Add the main menu item
            var addResult = await _menuItemService.AddMenuItemAsync(AddModel, relativeImagePath);

            if (addResult.Success && addResult.NewItemId.HasValue)
            {
                int newItemId = addResult.NewItemId.Value; // << CAPTURE THE newItemId HERE

                // 2. Save associated ingredients
                if (AddModel.ItemIngredients != null && AddModel.ItemIngredients.Any())
                {
                    foreach (var ingredientInput in AddModel.ItemIngredients)
                    {
                        try
                        {
                            await _itemIngredientQueryDB.AddItemIngredientAsync(
                                newItemId, // Use the captured newItemId
                                ingredientInput.IngredientId,
                                ingredientInput.QuantityRequired);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Error saving ingredient association: IngredientId {IngredientId} for menu item ID {MenuItemId}",
                                ingredientInput.IngredientId, newItemId);
                            // Consider how to handle this - maybe add an error to TempData or ModelState
                        }
                    }
                }

                TempData["SuccessMessage"] = $"Item '{AddModel.Name}' added successfully with ID {newItemId}.";
                return RedirectToPage(); // PRG pattern
            }
            else
            {
                if (!string.IsNullOrEmpty(relativeImagePath))
                {
                    _imageFileService.DeleteImage(relativeImagePath, _hostingEnvironment.WebRootPath);
                }
                ModelState.AddModelError(string.Empty, addResult.ErrorMessage ?? "Failed to save the new item.");
                return Page();
            }
        }

        public async Task<IActionResult> OnPostEditAsync()
        {
            await PopulateSelectListsAsync(EditModel.MenuId, EditModel.CategoryId);
            EditModel.Allergies ??= new Dictionary<string, bool>();

            foreach (var allergenName in ManageMenuItemsModel.AvailableAllergens)
            {
                var key = allergenName.ToLowerInvariant();
                var formValue = Request.Form[$"EditModel.Allergies[{key}]"];
                EditModel.Allergies[key] = !string.IsNullOrEmpty(formValue) && formValue.ToString().Split(',').Contains("true", StringComparer.OrdinalIgnoreCase);
            }

            EditModel.UpdateAllergenBooleansFromDictionary();
            _logger.LogInformation("After UpdateAllergenBooleansFromDictionary: Milk={Milk}, Eggs={Eggs}", EditModel.Milk, EditModel.Eggs);


            string? relativeImagePath = null;
            if (EditUploadedImage != null && EditUploadedImage.Length > 0)
            {
                using (var imageStream = EditUploadedImage.OpenReadStream())
                {
                    var imageResult = await _imageFileService.SaveImageAsync(
                        imageStream, EditUploadedImage.FileName, _hostingEnvironment.WebRootPath);
                    if (!imageResult.Success)
                    {
                        ModelState.AddModelError("EditUploadedImage", imageResult.ErrorMessage ?? "Error saving image.");
                        return Page();
                    }
                    relativeImagePath = imageResult.RelativePath;
                }
            }

            // 1. Update the main menu item
            var updateResult = await _menuItemService.UpdateMenuItemAsync(EditModel, relativeImagePath);

            if (updateResult.Success)
            {
                // 2. Update associated ingredients (delete old, add new)
                if (EditModel.Id > 0)
                {
                    await _itemIngredientQueryDB.RemoveAllIngredientsForItemAsync(EditModel.Id);
                    if (EditModel.ItemIngredients != null && EditModel.ItemIngredients.Any())
                    {
                        foreach (var ingredientInput in EditModel.ItemIngredients)
                        {
                            try
                            {
                                await _itemIngredientQueryDB.AddItemIngredientAsync(
                                    EditModel.Id,
                                    ingredientInput.IngredientId,
                                    ingredientInput.QuantityRequired);
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex, "Error saving ingredient association for updated item: IngId {IngId}, ItemId {ItemId}",
                                    ingredientInput.IngredientId, EditModel.Id);
                            }
                        }
                    }
                }

                TempData["SuccessMessage"] = $"Item '{EditModel.Name}' updated successfully.";
                return RedirectToPage();
            }
            else
            {
                ModelState.AddModelError(string.Empty, updateResult.ErrorMessage ?? "Failed to update the item.");
                // If image was saved but DB update failed, delete new image
                if (!string.IsNullOrEmpty(relativeImagePath) && !string.Equals(relativeImagePath, updateResult.OldImagePathToPotentiallyDelete))
                {
                    _imageFileService.DeleteImage(relativeImagePath, _hostingEnvironment.WebRootPath);
                }
                return RedirectToPage();
            }
        }

        public async Task<IActionResult> OnPostRemoveAsync()
        {
            // Before deleting the item, remove its ingredient associations
            await _itemIngredientQueryDB.RemoveAllIngredientsForItemAsync(ItemToRemoveId);

            var deleteResult = await _menuItemService.DeleteMenuItemAsync(ItemToRemoveId);

            if (deleteResult.Success)
            {
                TempData["SuccessMessage"] = $"Item with ID {ItemToRemoveId} removed successfully.";
                if (!string.IsNullOrWhiteSpace(deleteResult.ImagePathToPotentiallyDelete))
                {
                    _imageFileService.DeleteImage(deleteResult.ImagePathToPotentiallyDelete, _hostingEnvironment.WebRootPath);
                }
            }
            else
            {
                TempData["ErrorMessage"] = deleteResult.ErrorMessage ?? $"Failed to remove item with ID {ItemToRemoveId}.";
            }
            return RedirectToPage(); // Removed activeTab, let OnGet handle state
        }


        // --- JSON Handlers for AJAX ---
        public async Task<JsonResult> OnGetSearchIngredientsAsync(string term, int? menuId)
        {
            if (string.IsNullOrWhiteSpace(term) || term.Length < 2)
            {
                return new JsonResult(new List<object>());
            }
            int restaurantId = 0;
            if (menuId.HasValue && menuId.Value > 0)
            {
                var menuDetails = await _menuItemService.GetMenuDetailsByIdAsync(menuId.Value);
                if (menuDetails != null) restaurantId = menuDetails.RestaurantId;
                else _logger.LogWarning("OnGetSearchIngredientsAsync: Menu with ID {MenuId} not found.", menuId.Value);
            }
            if (restaurantId == 0)
            {
                var currentUserRestaurant = await GetCurrentUserRestaurantAsync();
                if (currentUserRestaurant != null) restaurantId = currentUserRestaurant.Id;
                else
                {
                    _logger.LogError("OnGetSearchIngredientsAsync: Could not determine Restaurant ID.");
                    return new JsonResult(new { error = "Unable to determine restaurant context for ingredient search." });
                }
            }
            if (restaurantId == 0) return new JsonResult(new { error = "Invalid restaurant context." });

            try
            {
                var ingredients = _ingredientQueryDB.SearchIngredientsByName(restaurantId, term);
                var result = ingredients.Select(i => new { id = i.Id, label = i.Name, value = i.Name }).ToList();
                return new JsonResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching ingredients for RestId {RestId}, Term {Term}", restaurantId, term);
                return new JsonResult(new { error = "An error occurred while searching ingredients." });
            }
        }

        public async Task<JsonResult> OnGetItemDetailsAsync(int itemId)
        {
            if (itemId <= 0) return new JsonResult(new { error = "Invalid item ID." }) { StatusCode = 400 };
            try
            {
                var menuItemViewModel = await _menuItemService.GetMenuItemForEditAsync(itemId);
                if (menuItemViewModel == null) return new JsonResult(new { error = "Menu item not found." }) { StatusCode = 404 };

                // GetMenuItemForEditAsync should already populate AssociatedIngredients
                // If not, you'd fetch them here:
                menuItemViewModel.AssociatedIngredients = await _itemIngredientQueryDB.GetIngredientsForItemAsync(itemId);

                // Ensure the response matches what the JS expects for edit modal population
                // (id, name, description, price, menuId, categoryId, imagePath, availability,
                //  calories, carbs, proteins, fats, allergies (dictionary), itemIngredients (list))
                return new JsonResult(new
                {
                    id = menuItemViewModel.Id,
                    name = menuItemViewModel.Name,
                    description = menuItemViewModel.Description,
                    price = menuItemViewModel.Price,
                    menuId = menuItemViewModel.MenuId,
                    categoryId = menuItemViewModel.CategoryId,
                    imagePath = menuItemViewModel.Image,
                    availability = menuItemViewModel.Availability,
                    calories = menuItemViewModel.Calories,
                    carbohydrates = menuItemViewModel.Carbohydrates,
                    proteins = menuItemViewModel.Proteins,
                    fats = menuItemViewModel.Fats,
                    allergies = menuItemViewModel.Allergies, // Ensure this is populated correctly
                    itemIngredients = menuItemViewModel.AssociatedIngredients // Ensure this is populated by GetMenuItemForEditAsync
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching item details for ID {ItemId}", itemId);
                return new JsonResult(new { error = "An error occurred while fetching item details." }) { StatusCode = 500 };
            }
        }

        private async Task<Restaurant?> GetCurrentUserRestaurantAsync()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int userId))
            {
                _logger.LogWarning("GetCurrentUserRestaurantAsync: User ID claim (NameIdentifier) not found or invalid: {UserIdString}", userIdString);
                return null;
            }
            try
            {
                return await _restaurantDB.GetRestaurantByOwnerUserIdAsync(userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching restaurant for user ID {UserId}", userId);
                return null;
            }
        }
    }
}