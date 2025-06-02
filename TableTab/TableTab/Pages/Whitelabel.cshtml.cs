using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TableTab.Services;
using Models;   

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

        public string? Message { get; set; }

        public void OnGet()
        {
            Settings = _whitelabelService.GetTheme();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                Message = "Please correct the errors.";
                return Page();
            }

            _whitelabelService.SaveTheme(Settings); // Save to session, db, file, etc.
            Message = "Whitelabel settings saved!";
            return RedirectToPage();
        }
    }
}

