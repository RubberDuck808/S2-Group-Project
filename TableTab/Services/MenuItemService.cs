using DTO;
// using Microsoft.Data.SqlClient; // No longer directly needed in this service
using Models;
using Models.MenuItem_Models;
using MSSQL; // Your DAL namespace
using Services;

// using Services; // Usually, a class in the Services namespace doesn't reference the namespace itself
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TableTab.Models;
using TableTab.ViewModels;

namespace TableTab.Services
{
    public class MenuItemService
    {
        private readonly ManageMenuDB _menuDb; // DAL
        private readonly ItemIngredientQueryDB _itemIngredientQueryDB;

        // Remove _connectionString field from here, ManageMenuDB handles its own.
        // private readonly string _connectionString;

        public MenuItemService(ManageMenuDB menuDb, ItemIngredientQueryDB itemIngredientQueryDB)
        {
            _menuDb = menuDb ?? throw new ArgumentNullException(nameof(menuDb));
            _itemIngredientQueryDB = itemIngredientQueryDB ?? throw new ArgumentNullException(nameof(itemIngredientQueryDB));
        }

        public async Task<List<Menu>> GetCategoriesForSelectListAsync()
        {
            // Assuming _menuDb has a method to fetch categories that returns List<Menu>
            // (as per your previous working setup)
            return await _menuDb.GetCategoriesFromDbForSelectListAsync();
        }

        // ***** THIS IS THE CRITICAL CHANGE *****
        public async Task<MenuDetailsDto?> GetMenuDetailsByIdAsync(int menuId)
        {
            if (menuId <= 0) return null; // Basic validation

            // Delegate the database call to the ManageMenuDB service
            // The GetMenuDetailsFromDbAsync method needs to exist in ManageMenuDB.cs
            return await _menuDb.GetMenuDetailsFromDbAsync(menuId);
        }
        // ***** END OF CRITICAL CHANGE *****


        public async Task<AddItemResult> AddMenuItemAsync(AddMenuItemViewModel model, string? relativeImagePath)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));

            var allergiesLower = model.Allergies?.Select(a => a.ToLowerInvariant()).ToHashSet() ?? new HashSet<string>();
            bool milk = allergiesLower.Contains("milk");
            bool eggs = allergiesLower.Contains("eggs");
            bool fish = allergiesLower.Contains("fish");
            bool peanuts = allergiesLower.Contains("peanuts");
            bool wheat = allergiesLower.Contains("wheat");
            bool soybeans = allergiesLower.Contains("soybeans");

            try
            {
                int newId = await _menuDb.AddItemAsync(
                   menuId: model.MenuId, name: model.Name, description: model.Description,
                   price: model.Price, categoryId: model.CategoryId, imageUrl: relativeImagePath,
                   availability: model.Availability, calories: model.Calories, proteins: model.Proteins,
                   carbohydrates: model.Carbohydrates, fats: model.Fats, milk: milk, eggs: eggs,
                   fish: fish, peanuts: peanuts, wheat: wheat, soybeans: soybeans
                );

                if (newId > 0)
                {
                    return new AddItemResult { Success = true, NewItemId = newId };
                }
                else
                {
                    return new AddItemResult { Success = false, ErrorMessage = "Failed to save the new item to the database." };
                }
            }
            catch (Exception ex)
            {
                // Log ex
                return new AddItemResult { Success = false, ErrorMessage = $"An unexpected error occurred while adding the item: {ex.Message}" };
            }
        }

        public async Task<UpdateItemResult> UpdateMenuItemAsync(EditMenuItemViewModel model, string? newRelativeImagePath)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            try
            {
                model.AddAll();

                bool milk = model.Allergies.GetValueOrDefault("milk", false);
                bool eggs = model.Allergies.GetValueOrDefault("eggs", false);
                bool fish = model.Allergies.GetValueOrDefault("fish", false);
                bool peanuts = model.Allergies.GetValueOrDefault("peanuts", false);
                bool wheat = model.Allergies.GetValueOrDefault("wheat", false);
                bool soybeans = model.Allergies.GetValueOrDefault("soybeans", false);

                string? oldImagePath = null;
                string? imagePathToUse = await _menuDb.GetItemImageUrlAsync(model.Id); // Get current before potentially changing

                if (!string.IsNullOrWhiteSpace(newRelativeImagePath))
                {
                    oldImagePath = imagePathToUse; // Store the old one if a new one is provided
                    imagePathToUse = newRelativeImagePath;
                }
                // If newRelativeImagePath is null/whitespace, imagePathToUse remains the current image path.
                // If you want to allow clearing the image, this logic might need adjustment
                // or pass an explicit signal to _menuDb.UpdateItemAsync.

                bool success = await _menuDb.UpdateItemAsync(
                    id: model.Id,
                    name: model.Name,
                    description: model.Description,
                    price: model.Price,
                    imageUrl: imagePathToUse, // Pass the determined image path
                    availability: model.Availability,
                    calories: model.Calories,
                    proteins: model.Proteins,
                    carbohydrates: model.Carbohydrates,
                    fats: model.Fats,
                    menu: model.MenuId,
                    category: model.CategoryId,
                    milk: milk,
                    eggs: eggs,
                    fish: fish,
                    peanuts: peanuts,
                    wheat: wheat,
                    soybeans: soybeans
                );

                if (!success)
                {
                    return new UpdateItemResult
                    {
                        Success = false,
                        ErrorMessage = "Failed to update the item in database."
                    };
                }

                return new UpdateItemResult
                {
                    Success = true,
                    OldImagePathToPotentiallyDelete = oldImagePath, // Only non-null if image was changed
                    UpdatedItemId = model.Id
                };
            }
            catch (Exception ex)
            {
                // Log ex
                return new UpdateItemResult
                {
                    Success = false,
                    ErrorMessage = $"An error occurred while updating the item: {ex.Message}"
                };
            }
        }

        public async Task<DeleteItemResult> DeleteMenuItemAsync(int itemId)
        {
            if (itemId <= 0) return new DeleteItemResult { Success = false, ErrorMessage = "Invalid item ID." };

            string? imagePathToDelete = null;
            try
            {
                imagePathToDelete = await _menuDb.GetItemImageUrlAsync(itemId);
                bool success = await _menuDb.DeleteItemAsync(itemId);

                if (success)
                {
                    return new DeleteItemResult { Success = true, ImagePathToPotentiallyDelete = imagePathToDelete };
                }
                else
                {
                    return new DeleteItemResult { Success = false, ErrorMessage = "Failed to remove item from the database." };
                }
            }
            catch (Exception ex)
            {
                // Log ex
                return new DeleteItemResult { Success = false, ErrorMessage = $"An unexpected error occurred during item deletion: {ex.Message}" };
            }
        }

        public async Task<EditMenuItemViewModel?> GetMenuItemForEditAsync(int itemId)
        {
            var itemFromDb = await _menuDb.GetItemByIdAsync(itemId);

            if (itemFromDb != null)
            {
                // The Allergies dictionary is populated by the AddAll() method in EditMenuItemViewModel
                // which should be called when the boolean flags are set (as they are in GetItemByIdAsync).
                // Calling it here again ensures it if it wasn't.
                itemFromDb.AddAll();
            }
            return itemFromDb;
        }
        public async Task<string?> GetMenuItemImageUrlAsync(int itemId)
        {
            return await _menuDb.GetItemImageUrlAsync(itemId);
        }

        public async Task<IEnumerable<dynamic>> GetItemsForSelectListAsync() // This seems to be for a different dropdown
        {
            return await _menuDb.GetItemsForSelectListAsync();
        }

        public async Task<List<Menu>> GetMenusForSelectListAsync()
        {
            return await _menuDb.GetMenusForSelectListAsync();
        }

        public async Task<List<EditMenuItemViewModel>> GetMenuItemsAsync()
        {
            {
                var items = await _menuDb.GetItemsAsync(); // This should return List<EditMenuItemViewModel>
                if (items != null)
                {
                    foreach (var itemVm in items)
                    {
                        itemVm.AddAll(); // For Allergies dictionary
                                         // *** THIS IS CRITICAL FOR DISPLAYING INGREDIENTS IN THE LIST ***
                        itemVm.AssociatedIngredients = await _itemIngredientQueryDB.GetIngredientsForItemAsync(itemVm.Id);
                    }
                }
                return items ?? new List<EditMenuItemViewModel>();
            }
        }
    }
}
