using Models;
using MSSQL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TableTab.Models;

namespace Services
{
    public class CategoriesServices
    {
        private readonly CategoryItemQueryDb _categoryDb; // DAL

        public CategoriesServices(CategoryItemQueryDb menuDb)
        {
            _categoryDb = menuDb ?? throw new ArgumentNullException(nameof(menuDb));
        }

        public async Task<List<CategoryItem>> GetCategoriesAsync()
        {
            // Fetch categories from the database
            return await _categoryDb.GetCategories();
        }

        public async Task<AddItemResult> AddCategoryAsync(string name, string? imagePath)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return new AddItemResult { Success = false, ErrorMessage = "Category name cannot be empty." };
            }
            try
            {
                int newId = await _categoryDb.InsertIntoCategories(name,imagePath);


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
                return new AddItemResult { Success = false, ErrorMessage = ex.Message };
            }
        }

        public async Task<UpdateItemResult> EditCategoryAsync(int? id, string? name, string? path)
        {
            if (id <= 0)
            {
                return new UpdateItemResult { Success = false, ErrorMessage = "Invalid category ID." };
            }
            try
            {
                // Assuming you have a method to update the category in the database
                bool updated = await _categoryDb.UpdateCategoryAsync(id, name, path);
                if (updated)
                {
                    return new UpdateItemResult { Success = true };
                }
                else
                {
                    return new UpdateItemResult { Success = false, ErrorMessage = "Failed to update the category." };
                }
            }
            catch (Exception ex)
            {
                return new UpdateItemResult { Success = false, ErrorMessage = ex.Message };
            }
        }

        public async Task<DeleteItemResult> DeleteCategoryAsync(int id)
        {
            if (id <= 0)
            {
                return new DeleteItemResult { Success = false, ErrorMessage = "Invalid category ID." };
            }
            try
            {
                bool deleted = await _categoryDb.DeleteCategoryAsync(id);
                if (deleted)
                {
                    return new DeleteItemResult { Success = true };
                }
                else
                {
                    return new DeleteItemResult { Success = false, ErrorMessage = "Failed to delete the category." };
                }
            }
            catch (Exception ex)
            {
                return new DeleteItemResult { Success = false, ErrorMessage = ex.Message };
            }
        }
    }
}
