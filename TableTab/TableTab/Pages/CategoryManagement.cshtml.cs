using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MSSQL;
using Services;
using TableTab.Models;
using TableTab.Services;

namespace TableTab.Pages
{
    [Authorize(Roles = "Admin")]
    public class CategoryManagementModel : PageModel
    {
        private readonly CategoriesServices _categoryItemQueryDb;
        private readonly ImageFileService _imageFileService;
        private readonly IWebHostEnvironment _hostingEnvironment;

        public CategoryManagementModel(
            CategoriesServices categoryItemQueryDb,
            ImageFileService imageFileService,
            IWebHostEnvironment hostingEnvironment)
        {
            _categoryItemQueryDb = categoryItemQueryDb ?? throw new ArgumentNullException(nameof(categoryItemQueryDb));
            _imageFileService = imageFileService;
            _hostingEnvironment = hostingEnvironment;
        }

        [BindProperty]
        public string Name { get; set; }

        [BindProperty]
        public CategoryItem EditModel { get; set; }

        [BindProperty]
        public IFormFile? AddUploadedImage { get; set; }

        [BindProperty]
        public IFormFile? EditUploadedImage { get; set; }

        public List<CategoryItem> Categories { get; private set; } = new List<CategoryItem>();

        public async Task OnGetAsync(string searchTerm)
        {
            var allCategories = await _categoryItemQueryDb.GetCategoriesAsync();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.ToLowerInvariant();
                Categories = allCategories.Where(u =>
                    (u.Name != null && u.Name.ToLower().Contains(searchTerm))
                ).ToList();
            }
            else
            {
                Categories = allCategories;
            }
        }

        public async Task<IActionResult> OnPostAddAsync()
        {
            if (!ModelState.IsValid)
            {
                Categories = await _categoryItemQueryDb.GetCategoriesAsync();
                return Page();
            }

            string? relativeImagePath = null;
            if (AddUploadedImage != null && AddUploadedImage.Length > 0)
            {
                using (var imageStream = AddUploadedImage.OpenReadStream())
                {
                    var imageResult = await _imageFileService.SaveImageAsync(
                        imageStream,
                        AddUploadedImage.FileName,
                        _hostingEnvironment.WebRootPath);

                    if (!imageResult.Success)
                    {
                        ModelState.AddModelError("AddUploadedImage", imageResult.ErrorMessage ?? "Error saving image.");
                        Categories = await _categoryItemQueryDb.GetCategoriesAsync();
                        return Page();
                    }
                    relativeImagePath = imageResult.RelativePath;
                }
            }

            var addResult = await _categoryItemQueryDb.AddCategoryAsync(Name, relativeImagePath);

            if (addResult.Success)
            {
                TempData["SuccessMessage"] = $"Category '{Name}' added successfully.";
                return RedirectToPage();
            }
            else
            {
                if (!string.IsNullOrEmpty(relativeImagePath))
                {
                    _imageFileService.DeleteImage(relativeImagePath, _hostingEnvironment.WebRootPath);
                }
                ModelState.AddModelError(string.Empty, addResult.ErrorMessage ?? "Failed to save the new category.");
                Categories = await _categoryItemQueryDb.GetCategoriesAsync();
                return Page();
            }
        }

        public async Task<IActionResult> OnPostEditAsync()
        {
            foreach (var modelStateEntry in ModelState)
            {
                foreach (var error in modelStateEntry.Value.Errors)
                {
                    Console.WriteLine($"Key: {modelStateEntry.Key}, Error: {error.ErrorMessage}");
                }
            }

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
                        Categories = await _categoryItemQueryDb.GetCategoriesAsync();
                        return Page();
                    }
                    relativeImagePath = imageResult.RelativePath;
                }
            }

            var editResult = await _categoryItemQueryDb.EditCategoryAsync(
                EditModel.Id,
                EditModel.Name,
                relativeImagePath);

            if (editResult.Success)
            {
                TempData["SuccessMessage"] = $"Category updated successfully.";
                return RedirectToPage();
            }
            else
            {
                if (!string.IsNullOrEmpty(relativeImagePath))
                {
                    _imageFileService.DeleteImage(relativeImagePath, _hostingEnvironment.WebRootPath);
                }
                ModelState.AddModelError(string.Empty, editResult.ErrorMessage ?? "Failed to update the category.");
                Categories = await _categoryItemQueryDb.GetCategoriesAsync();
                return Page();
            }
        }

        public async Task<IActionResult> OnPostRemoveAsync(int ItemToRemoveId)
        {
            if (ItemToRemoveId <= 0)
            {
                ModelState.AddModelError(string.Empty, "Invalid category ID.");
                Categories = await _categoryItemQueryDb.GetCategoriesAsync();
                return Page();
            }

            var deleteResult = await _categoryItemQueryDb.DeleteCategoryAsync(ItemToRemoveId);

            if (deleteResult.Success)
            {
                TempData["SuccessMessage"] = "Category deleted successfully.";
                return RedirectToPage();
            }
            else
            {
                ModelState.AddModelError(string.Empty, deleteResult.ErrorMessage ?? "Failed to delete the category.");
                Categories = await _categoryItemQueryDb.GetCategoriesAsync();
                return Page();
            }
        }

    }
}