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
namespace TableTab.Pages
{
    [Authorize(Roles = "Admin")]
    public class ManageMenuItemsModel : PageModel
    {
        private readonly MenuItemService _menuItemService;
        private readonly ImageFileService _imageFileService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        public SelectList? CategoriesSelectList { get; private set; }

        // Constructor
        public ManageMenuItemsModel(MenuItemService menuItemService, ImageFileService imageFileService, IWebHostEnvironment hostingEnvironment)
        {
            _menuItemService = menuItemService ?? throw new ArgumentNullException(nameof(menuItemService));
            _imageFileService = imageFileService ?? throw new ArgumentNullException(nameof(imageFileService));
            _hostingEnvironment = hostingEnvironment ?? throw new ArgumentNullException(nameof(hostingEnvironment));

            // Initialize ViewModels if they are not auto-initialized by model binding or complex objects
            AddModel = new AddMenuItemViewModel();
            EditModel = new EditMenuItemViewModel();
        }

        // === Properties for Data Binding ===
        [BindProperty]
        public AddMenuItemViewModel AddModel { get; set; }
        [BindProperty]
        public IFormFile? AddUploadedImage { get; set; } // For new item image
        [BindProperty(SupportsGet = true)]
        public int? SelectedItemId { get; set; } // For loading item to edit
        [BindProperty]
        public EditMenuItemViewModel EditModel { get; set; }
        [BindProperty]
        public IFormFile? EditUploadedImage { get; set; } // For updating item image
        [BindProperty]
        public int ItemToRemoveId { get; set; } // For removing an item

        // === Properties for View Logic ===
        public SelectList? MenuItemsSelectList { get; private set; }
        public SelectList? MenusSelectList { get; private set; }
        public string? CurrentEditImageUrl { get; private set; }
        public string ActiveTab { get; private set; } = "add"; // Default active tab


        //public List<EditMenuItemViewModel> AllMenuItems { get; private set; } = new();

        public static string[] AvailableAllergens { get; } = new[]
        {
            "Milk", "Eggs", "Fish", "Peanuts", "Wheat", "Soybeans"
        };

        // Helper to populate select lists for the UI
        private async Task PopulateSelectListsAsync(int? currentSelectedMenuId = null, int? currentSelectedItemId = null, int? currentSelectedCategoryId = null) // Added categoryId
        {
            var itemsData = await _menuItemService.GetItemsForSelectListAsync();
            MenuItemsSelectList = new SelectList(itemsData, "Id", "Name", currentSelectedItemId);

            var menusData = await _menuItemService.GetMenusForSelectListAsync();
            MenusSelectList = new SelectList(menusData, "Id", "Name", currentSelectedMenuId);

            // NEW: Populate categories
            var categoriesData = await _menuItemService.GetCategoriesForSelectListAsync();
            CategoriesSelectList = new SelectList(categoriesData, "Id", "Name", currentSelectedCategoryId);
        }
        // --- OnGet: Load initial data ---
   
           public async Task OnGetAsync(string? targetTab)
        {
            ActiveTab = targetTab ?? (SelectedItemId.HasValue ? "edit" : "add");

            // Pass AddModel.CategoryId or EditModel.CategoryId if they exist and you want to pre-select
            await PopulateSelectListsAsync(AddModel?.MenuId, null, AddModel?.CategoryId); // For Add tab
                                                                                          // For Edit tab, you'd pass EditModel.CategoryId if loading an item

           // AllMenuItems = await _menuItemService.GetMenuItemsAsync();

            if (ActiveTab == "edit" && SelectedItemId.HasValue) // Simplified condition
            {
                var itemViewModel = await _menuItemService.GetMenuItemForEditAsync(SelectedItemId.Value);
                if (itemViewModel != null)
                {
                    EditModel = itemViewModel;
                    CurrentEditImageUrl = await _menuItemService.GetMenuItemImageUrlAsync(SelectedItemId.Value);
                    // Repopulate with EditModel values after loading
                    await PopulateSelectListsAsync(EditModel.MenuId, EditModel.Id, EditModel.CategoryId);
                }
                else
                {
                    TempData["ErrorMessage"] = $"Item with ID {SelectedItemId.Value} not found.";
                    SelectedItemId = null; // Clear invalid ID
                    ActiveTab = "edit"; // Stay on edit to show message, or redirect
                    EditModel = new EditMenuItemViewModel(); // Reset EditModel
                }
            }
            else
            {
                EditModel = new EditMenuItemViewModel(); // Ensure EditModel is fresh if no item selected
                CurrentEditImageUrl = null;
            }
        }

        // --- OnPostAdd: Handle submission from the Add Item tab ---
        public async Task<IActionResult> OnPostAddAsync()
        {
            ActiveTab = "add";

            await PopulateSelectListsAsync(AddModel.MenuId);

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
                        await PopulateSelectListsAsync(AddModel.MenuId);
                        return Page();
                    }
                    relativeImagePath = imageResult.RelativePath;
                }
            }

            var addResult = await _menuItemService.AddMenuItemAsync(AddModel, relativeImagePath);

            if (addResult.Success)
            {
                TempData["SuccessMessage"] = $"Item '{AddModel.Name}' added successfully with ID {addResult.NewItemId}.";
                return RedirectToPage(new { activeTab = "add" });
            }
            else
            {
                if (!string.IsNullOrEmpty(relativeImagePath))
                {
                    // Use the refactored service for deletion
                    _imageFileService.DeleteImage(relativeImagePath, _hostingEnvironment.WebRootPath);
                }
                ModelState.AddModelError(string.Empty, addResult.ErrorMessage ?? "Failed to save the new item.");
                await PopulateSelectListsAsync(AddModel.MenuId);
                return Page();
            }
        }


        // --- OnPostEdit: Handle submission from the Edit Item tab ---
        public async Task<IActionResult> OnPostEditAsync()
        {
            ActiveTab = "edit";
            
                await PopulateSelectListsAsync(EditModel.MenuId, EditModel.Id);
                if (string.IsNullOrEmpty(CurrentEditImageUrl) && EditModel.Id > 0)
                    CurrentEditImageUrl = await _menuItemService.GetMenuItemImageUrlAsync(EditModel.Id);
            

            string? newRelativeImagePath = null;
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
                        ModelState.AddModelError("EditUploadedImage", imageResult.ErrorMessage ?? "Error saving new image.");
                        await PopulateSelectListsAsync(EditModel.MenuId, EditModel.Id);
                        CurrentEditImageUrl = await _menuItemService.GetMenuItemImageUrlAsync(EditModel.Id);
                        return Page();
                    }
                    newRelativeImagePath = imageResult.RelativePath;
                }
            }

            var updateResult = await _menuItemService.UpdateMenuItemAsync(EditModel, newRelativeImagePath);

            if (updateResult.Success)
            {
                TempData["SuccessMessage"] = $"Item '{EditModel.Name}' updated successfully.";
                if (!string.IsNullOrWhiteSpace(updateResult.OldImagePathToPotentiallyDelete))
                {
                    _imageFileService.DeleteImage(updateResult.OldImagePathToPotentiallyDelete, _hostingEnvironment.WebRootPath);
                }
                return RedirectToPage(new { SelectedItemId = EditModel.Id, activeTab = "edit" });
            }
            else
            {
                if (!string.IsNullOrEmpty(newRelativeImagePath))
                {
                    _imageFileService.DeleteImage(newRelativeImagePath, _hostingEnvironment.WebRootPath);
                }
                ModelState.AddModelError(string.Empty, updateResult.ErrorMessage ?? "Failed to update the item.");
                await PopulateSelectListsAsync(EditModel.MenuId, EditModel.Id);
                CurrentEditImageUrl = await _menuItemService.GetMenuItemImageUrlAsync(EditModel.Id);
                return Page();
            }
        }

        // --- OnPostRemove: Handle submission from the Remove Item tab ---
        public async Task<IActionResult> OnPostRemoveAsync()
        {
            ActiveTab = "remove";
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