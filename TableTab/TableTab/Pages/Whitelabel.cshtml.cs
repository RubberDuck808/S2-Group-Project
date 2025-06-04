using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TableTab.Services;
using Models;
using System.Threading.Tasks;

namespace TableTab.Pages
{
    public class WhitelabelModel : PageModel
    {
        private readonly WhitelabelService _whitelabelService;

        public WhitelabelModel(WhitelabelService whitelabelService)
        {
            _whitelabelService = whitelabelService;
        }

        [BindProperty]
        public WhitelabelSettings Settings { get; set; } = new WhitelabelSettings();

        [BindProperty]
        public IFormFile? LogoFile { get; set; }

        public string? Message { get; set; }

        
        public async Task<IActionResult> OnGetAsync(int restaurantId)
        {
            if (restaurantId <= 0)
            {
                Message = "Invalid restaurant ID.";
                return Page();
            }

            Settings = await _whitelabelService.GetThemeByRestaurantIdAsync(restaurantId)
                       ?? new WhitelabelSettings { RestaurantId = restaurantId };

            return Page();
        }


        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                Message = "Please correct the errors.";
                return Page();
            }

            bool hasChanges = false; 

            // Save uploaded logo file if provided
            if (LogoFile != null && LogoFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileExtension = Path.GetExtension(LogoFile.FileName);
                var fileName = $"restaurant_{Settings.RestaurantId}_logo{fileExtension}";
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await LogoFile.CopyToAsync(stream);
                }

                Settings.LogoUrl = $"/uploads/{fileName}";
                hasChanges = true; 
            }

            // Load original settings
            var original = await _whitelabelService.GetThemeByRestaurantIdAsync(Settings.RestaurantId);

            hasChanges = hasChanges || original == null ||
                original.PrimaryColor != Settings.PrimaryColor ||
                original.SecondaryColor != Settings.SecondaryColor ||
                original.CompanyName != Settings.CompanyName ||
                original.FaviconUrl != Settings.FaviconUrl ||
                original.CustomCss != Settings.CustomCss ||
                original.CustomJs != Settings.CustomJs ||
                original.HeaderHtml != Settings.HeaderHtml ||
                original.FooterHtml != Settings.FooterHtml ||
                original.Theme != Settings.Theme ||
                original.FontFamily != Settings.FontFamily ||
                original.CustomMetaTags != Settings.CustomMetaTags;

            if (!hasChanges)
            {
                Message = "No changes were made.";
                return Page();
            }

            Settings.UpdatedAt = DateTime.UtcNow;
            Settings.CreatedAt = original?.CreatedAt ?? DateTime.UtcNow;
            Settings.IsActive = true;

            await _whitelabelService.SaveThemeAsync(Settings);
            TempData["SuccessMessage"] = "Whitelabel settings saved.";
            return RedirectToPage(new { restaurantId = Settings.RestaurantId });
        }
    }
}
