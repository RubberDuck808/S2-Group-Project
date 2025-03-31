using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TableTab.Models;
using TableTab.Services;

namespace TableTab.Pages
{
    public class IndexModel : PageModel
    {
        public List<MenuItem> MenuItems { get; set; }

        public void OnGet()
        {
            var menuService = new MenuService();
            MenuItems = menuService.GetMenuItems();
        }
    }
}
