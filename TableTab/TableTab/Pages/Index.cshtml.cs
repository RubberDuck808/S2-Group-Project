using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using TableTab.Models;
using TableTab.Services;

namespace TableTab.Pages
{
    public class IndexModel : PageModel
    {
        public List<MenuItem> MenuItems { get; set; }
        public async Task GetTaskAsync()
        {

        }
        public void OnGet()
        {
            var menuService = new MenuService();
            MenuItems = menuService.GetMenuItems();
        }
    }
}
