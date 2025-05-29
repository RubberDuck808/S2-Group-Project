using Models.MenuItem_Models;
using MSSQL; // Your DAL namespace
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TableTab.Models;
using TableTab.ViewModels; // Your ViewModels namespace

namespace TableTab.Services // Or your preferred Services namespace
{
    // Result object for Add operation
    public class AddItemResult
    {
        public bool Success { get; set; }
        public int NewItemId { get; set; }
        public string? ErrorMessage { get; set; }
    }

    // Result object for Update operation
    public class UpdateItemResult
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public string? OldImagePathToPotentiallyDelete { get; set; }
        public int? UpdatedItemId { get; set; }
    }

    // Result object for Delete operation
    public class DeleteItemResult
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public string? ImagePathToPotentiallyDelete { get; set; } // Path of the image associated with the deleted item
    }


    public class MenuItemService
    {
        private readonly ManageMenuDB _menuDb; // DAL

        public MenuItemService(ManageMenuDB menuDb)
        {
            _menuDb = menuDb ?? throw new ArgumentNullException(nameof(menuDb));
        }
        public async Task<List<Menu>> GetCategoriesForSelectListAsync()
        {
            // Assuming _menuDb has a method to fetch categories
            // This is similar to GetItemsForSelectListAsync or GetMenusForSelectListAsync
            return await _menuDb.GetCategoriesFromDbForSelectListAsync(); // You'll need to implement this in ManageMenuDB
        }

        public async Task<AddItemResult> AddMenuItemAsync(AddMenuItemViewModel model, string? relativeImagePath)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));

            // Map ViewModel Allergens (List<string>) to Boolean Flags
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
                // 1. Ensure allergy dictionary is populated with lowercase keys
                model.AddAll();

                // 2. Extract individual allergen values using lowercase keys
                bool milk = model.Allergies.GetValueOrDefault("milk", false);
                bool eggs = model.Allergies.GetValueOrDefault("eggs", false);
                bool fish = model.Allergies.GetValueOrDefault("fish", false);
                bool peanuts = model.Allergies.GetValueOrDefault("peanuts", false);
                bool wheat = model.Allergies.GetValueOrDefault("wheat", false);
                bool soybeans = model.Allergies.GetValueOrDefault("soybeans", false);

                // 3. Handle image path logic
                string? oldImagePath = null;
                string? imagePathToUse = null;

                if (model.Id > 0)
                {
                    imagePathToUse = await _menuDb.GetItemImageUrlAsync(model.Id);
                    if (!string.IsNullOrWhiteSpace(newRelativeImagePath))
                    {
                        oldImagePath = imagePathToUse;
                        imagePathToUse = newRelativeImagePath;
                    }
                }
                else
                {
                    imagePathToUse = newRelativeImagePath;
                }

                // 4. Perform the update including MenuId and CategoryId
                bool success = await _menuDb.UpdateItemAsync(
                    id: model.Id,
                    name: model.Name,
                    description: model.Description,
                    price: model.Price,
                    imageUrl: imagePathToUse,
                    availability: model.Availability,
                    calories: model.Calories,
                    proteins: model.Proteins,
                    carbohydrates: model.Carbohydrates,
                    fats: model.Fats,
                    menu: model.MenuId,          // Add this
                    category: model.CategoryId,  // Add this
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
                    OldImagePathToPotentiallyDelete = oldImagePath,
                    UpdatedItemId = model.Id
                };
            }
            catch (Exception ex)
            {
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
            var itemFromDb = await _menuDb.GetItemByIdAsync(itemId); // This already gets the boolean flags

            if (itemFromDb != null)
            {
                // --- Populate the Allergies list from the boolean flags ---
                var selectedAllergens = new List<string>();
                if (itemFromDb.Milk) selectedAllergens.Add("Milk");
                if (itemFromDb.Eggs) selectedAllergens.Add("Eggs");
                if (itemFromDb.Fish) selectedAllergens.Add("Fish");
                if (itemFromDb.Peanuts) selectedAllergens.Add("Peanuts");
                if (itemFromDb.Wheat) selectedAllergens.Add("Wheat");
                if (itemFromDb.Soybeans) selectedAllergens.Add("Soybeans");
                //itemFromDb.Allergies = selectedAllergens; // Assign to the new property
                // --- End allergy list population ---
            }
            return itemFromDb;
        }
        public async Task<string?> GetMenuItemImageUrlAsync(int itemId)
        {
            return await _menuDb.GetItemImageUrlAsync(itemId);
        }

        // These methods just pass through to the DAL.
        // The DAL should return a type that can be easily used to create a SelectList in the PageModel.
        // Typically IEnumerable of an anonymous type or a simple DTO with Id and Name.
        public async Task<IEnumerable<dynamic>> GetItemsForSelectListAsync()
        {
            return await _menuDb.GetItemsForSelectListAsync();
        }

        public async Task<List<Menu>> GetMenusForSelectListAsync()
        {
            return await _menuDb.GetMenusForSelectListAsync();
        }

        public async Task<List<EditMenuItemViewModel>> GetMenuItemsAsync()
        {
            return await _menuDb.GetItemsAsync();

        }
    }
}