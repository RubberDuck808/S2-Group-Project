using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TableTab.Models;

namespace TableTab.Pages
{
    public class EditAddMenuItemModel : PageModel
    {
        public static string[] Categories = new[]
        {
            "Appetizers", "Main Course", "Desserts", "Beverages", "Sides", "Specials"
        };

        public static List<MenuItem> MenuItemsStorage { get; set; } = new()
        {
            new MenuItem { Id = 1, Name = "Margherita Pizza", Description = "Classic pizza with tomato sauce, mozzarella, and fresh basil.", Price = 8.99m, ImageUrl = "/images/margherita.jpg"},
            new MenuItem { Id = 2, Name = "Garlic Bread", Description = "Toasted bread slices with garlic butter and herbs.", Price = 3.49m, ImageUrl = "/images/garlicbread.jpg"},
            new MenuItem { Id = 3, Name = "Chocolate Lava Cake", Description = "Rich chocolate cake with a gooey center, served with vanilla ice cream.", Price = 5.25m,  ImageUrl = "/images/lavacake.jpg"},
            new MenuItem { Id = 4, Name = "Iced Latte", Description = "Chilled espresso mixed with milk and ice.", Price = 2.95m, ImageUrl = "/images/icedlatte.jpg"},
            new MenuItem { Id = 5, Name = "Caesar Salad", Description = "Romaine lettuce, croutons, Parmesan cheese, and Caesar dressing.", Price = 6.75m, ImageUrl = "/images/caesarsalad.jpg"},
            new MenuItem { Id = 6, Name = "Pumpkin Spice Pancakes", Description = "Fluffy pancakes with a seasonal pumpkin spice flavor.", Price = 7.50m, ImageUrl = "/images/pumpkinpancakes.jpg" } };
        [BindProperty]
        public MenuItem MenuItem { get; set; } = new();

        public bool IsEdit => MenuItem?.Id > 0;

        public IActionResult OnGet(int? id)
        {
            if (id.HasValue)
            {
                var item = MenuItemsStorage.FirstOrDefault(m => m.Id == id.Value);
                if (item == null)
                    return RedirectToPage("Index");

                MenuItem = new MenuItem
                {
                    Id = item.Id,
                    Name = item.Name,
                    Description = item.Description,
                    Price = item.Price,
                    ImageUrl = item.ImageUrl
                };
            }

            return Page();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            if (MenuItem.Id == 0)
            {
                MenuItem.Id = MenuItemsStorage.Any() ? MenuItemsStorage.Max(m => m.Id) + 1 : 1;
                MenuItemsStorage.Add(MenuItem);
            }
            else
            {
                var index = MenuItemsStorage.FindIndex(m => m.Id == MenuItem.Id);
                if (index >= 0)
                    MenuItemsStorage[index] = MenuItem;
            }

            return RedirectToPage("Index");
        }
    }
}
