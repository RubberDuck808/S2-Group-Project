using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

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
        }


        public void OnPost() 
        {

        }
    }

    public class MenuItem
    {

    }
}
