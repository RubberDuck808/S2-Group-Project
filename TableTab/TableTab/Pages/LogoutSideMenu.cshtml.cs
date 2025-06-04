using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TableTab.Pages
{
    public class LogoutSideMenuModel : PageModel
{
        public async Task<IActionResult> OnPostAsync()
        {
            // Clear auth cookie + session
            await HttpContext.SignOutAsync();
            HttpContext.Session.Clear();

            // Redirect to the logged out message page
            return RedirectToPage("/LoggedOut");
        }

        // Optional: block GET requests
        public IActionResult OnGet() => RedirectToPage("/Index");
    }
}
