using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TableTab.Pages
{
    public class ManualCodeModel : PageModel
    {
        public void OnGet()
        {
        }

        public IActionResult OnPostRedirect(string code)
        {
            return RedirectToPage("/Index", new { qr = code });
        }
    }
}
