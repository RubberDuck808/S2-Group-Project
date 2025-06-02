using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TableTab.Pages
{
    [Authorize(Roles = "Admin")]
    public class ManagerMainModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
