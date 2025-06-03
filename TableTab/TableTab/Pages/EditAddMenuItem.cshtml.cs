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
using Models.MenuItem_Models;
using Microsoft.AspNetCore.Authorization;
using TableTab.Models;
using MSSQL;
namespace TableTab.Pages
{
    [Authorize(Roles = "Admin")]
    public class ManageMenuItemsModel : PageModel
    {
        private readonly MenuItemService _menuItemService;
        private readonly ImageFileService _imageFileService;
        private readonly CategoryItemQueryDb _categoryItemQuery;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly ILogger<ManageMenuItemsModel> _logger;
        private readonly IngredientQueryDB _ingredientQueryDb;

        public SelectList? CategoriesSelectList { get; private set; }

        [BindProperty]
        public AddMenuItemViewModel AddModel { get; set; } = new();

        public static readonly List<string> AvailableAllergens = new() { "Milk", "Eggs", "Fish", "Peanuts", "Wheat", "Soybeans" };

        public ManageMenuItemsModel(
            MenuItemService menuItemService,
            ImageFileService imageFileService,
            IWebHostEnvironment hostingEnvironment,
            CategoryItemQueryDb categoryItemQueryDb,
            ILogger<ManageMenuItemsModel> logger,
            IngredientQueryDB ingredientQueryDb)
        {
            _menuItemService = menuItemService ?? throw new ArgumentNullException(nameof(menuItemService));
            _imageFileService = imageFileService ?? throw new ArgumentNullException(nameof(imageFileService));
            _hostingEnvironment = hostingEnvironment ?? throw new ArgumentNullException(nameof(hostingEnvironment));
            _categoryItemQuery = categoryItemQueryDb;
            _logger = logger;

            AddModel = new AddMenuItemViewModel();
            EditModel = new EditMenuItemViewModel();
            _ingredientQueryDb = ingredientQueryDb;
        }

        // === Properties for Data Binding ===

        [BindProperty]
        public IFormFile? AddUploadedImage { get; set; } // For new item image
        [BindProperty(SupportsGet = true)]
        public int? SelectedItemId { get; set; } // For loading item to edit
        [BindProperty]
        public EditMenuItemViewModel EditModel { get; set; } = new();

        public SelectList MenusSelectList { get; set; } = default!;
        public SelectList CategorySelectList { get; set; } = default!;
        [BindProperty]
        public IFormFile? EditUploadedImage { get; set; } // For updating item image
        [BindProperty]
        public int ItemToRemoveId { get; set; } // For removing an item

        // === Properties for View Logic ===
        public SelectList? MenuItemsSelectList { get; private set; }
        public string? CurrentEditImageUrl { get; private set; }

        public List<EditMenuItemViewModel> AllMenuItems { get; private set; } = new();

        // --- OnGet: Load initial data ---

        public List<CategoryItem> Categories { get; set; } = new();

        public List<Ingredient> Ingredients { get; set; } = new();


        public async Task OnGetAsync( int? editId, string searchTerm)
        {
            // Load the select lists first
            var menus = await _menuItemService.GetMenusForSelectListAsync();
            var categories = await _menuItemService.GetCategoriesForSelectListAsync();
            //var ingredienst = await _ingredientQueryDb.GetAllIngredients(menus.Select(x=>x.Restaurant));

            // Initialize without selected values first
            MenusSelectList = new SelectList(menus, "Id", "Name");
            CategorySelectList = new SelectList(categories, "Id", "Name");

            AllMenuItems = await _menuItemService.GetMenuItemsAsync();

            if (editId.HasValue)
            {
                EditModel = await _menuItemService.GetMenuItemForEditAsync(editId.Value);

                // Re-create select lists with selected values
                MenusSelectList = new SelectList(menus, "Id", "Name", EditModel.MenuId);
                CategorySelectList = new SelectList(categories, "Id", "Name", EditModel.CategoryId);
            }

            //var menus = await _menuItemService.GetMenusForSelectListAsync();
            //var categories = await _menuItemService.GetCategoriesForSelectListAsync();

            //if (!string.IsNullOrWhiteSpace(searchTerm))
            //{
            //    searchTerm = searchTerm.ToLowerInvariant();
            //    Categories = allCategories.Where(u =>
            //        (u.Name != null && u.Name.ToLower().Contains(searchTerm))
            //    ).ToList();
            //}
            //else
            //{
            //    Categories = allCategories;
            //}

        }

        // --- OnPostAdd: Handle submission from the Add Item tab ---
        public async Task<IActionResult> OnPostAddAsync()
        {
            string? relativeImagePath = null;
            if (AddUploadedImage != null && AddUploadedImage.Length > 0)
            {
                // Use the refactored service
                using (var imageStream = AddUploadedImage.OpenReadStream())
                {
                    var imageResult = await _imageFileService.SaveImageAsync(
                        imageStream,
                        AddUploadedImage.FileName,
                        _hostingEnvironment.WebRootPath); // Pass WebRootPath

                    if (!imageResult.Success)
                    {
                        ModelState.AddModelError("AddUploadedImage", imageResult.ErrorMessage ?? "Error saving image.");
                        return Page();
                    }
                    relativeImagePath = imageResult.RelativePath;
                }
            }

            var addResult = await _menuItemService.AddMenuItemAsync(AddModel, relativeImagePath);

            if (addResult.Success)
            {
                TempData["SuccessMessage"] = $"Item '{AddModel.Name}' added successfully with ID {addResult.NewItemId}.";
                return RedirectToPage();
            }
            else
            {
                if (!string.IsNullOrEmpty(relativeImagePath))
                {
                    // Use the refactored service for deletion
                    _imageFileService.DeleteImage(relativeImagePath, _hostingEnvironment.WebRootPath);
                }
                ModelState.AddModelError(string.Empty, addResult.ErrorMessage ?? "Failed to save the new item.");

                return Page();
            }
        }

        public async Task<IActionResult> OnPostEditAsync()
        {
            // First, initialize the allergies dictionary if it's null
            EditModel.Allergies ??= new Dictionary<string, bool>();

            // Process allergen checkboxes from the form
            foreach (var allergen in ManageMenuItemsModel.AvailableAllergens)
            {
                var key = allergen.ToLowerInvariant();
                var formValue = Request.Form[$"EditModel.Allergies[{key}]"];
                EditModel.Allergies[key] = formValue == "true";
            }

            // Update the boolean properties from the dictionary
            EditModel.Milk = EditModel.Allergies.GetValueOrDefault("milk", false);
            EditModel.Eggs = EditModel.Allergies.GetValueOrDefault("eggs", false);
            EditModel.Fish = EditModel.Allergies.GetValueOrDefault("fish", false);
            EditModel.Peanuts = EditModel.Allergies.GetValueOrDefault("peanuts", false);
            EditModel.Wheat = EditModel.Allergies.GetValueOrDefault("wheat", false);
            EditModel.Soybeans = EditModel.Allergies.GetValueOrDefault("soybeans", false);

            // Handle image upload if a new file was provided
            string? relativeImagePath = null;
            if (EditUploadedImage != null && EditUploadedImage.Length > 0)
            {
                using (var imageStream = EditUploadedImage.OpenReadStream())
                {
                    var imageResult = await _imageFileService.SaveImageAsync(
                        imageStream,
                        EditUploadedImage.FileName,
                        _hostingEnvironment.WebRootPath);

                    if (!imageResult.Success)
                    {
                        ModelState.AddModelError("EditUploadedImage", imageResult.ErrorMessage ?? "Error saving image.");
                        return Page();
                    }
                    relativeImagePath = imageResult.RelativePath;
                }
            }

            // Update the menu item
            var updateResult = await _menuItemService.UpdateMenuItemAsync(EditModel, relativeImagePath);

            if (updateResult.Success)
            {
                TempData["SuccessMessage"] = $"Item '{EditModel.Name}' updated successfully.";
                return RedirectToPage();
            }
            else
            {
                ModelState.AddModelError(string.Empty, updateResult.ErrorMessage ?? "Failed to update the item.");
                return Page();
            }
        }

        // --- OnPostRemove: Handle submission from the Remove Item tab ---
        public async Task<IActionResult> OnPostRemoveAsync()
        {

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
            return RedirectToPage(new { activeTab = "remove" });
        }
    }
}