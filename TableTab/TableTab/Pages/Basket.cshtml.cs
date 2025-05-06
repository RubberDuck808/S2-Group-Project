using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;

namespace TableTab.Pages
{
    public class BasketModel : PageModel
    {
        public List<BasketItem> BasketItems { get; set; } = new List<BasketItem>();
        public decimal Total { get; set; }
        public int TableNumber { get; set; }

        public void OnGet()
        {
            BasketItems = new List<BasketItem>
            {
                new BasketItem { Name = "Sushi Platter", Quantity = 2, Price = 12.99m },
                // new BasketItem { Name = "Tempura", Quantity = 1, Price = 8.50m },
                // new BasketItem { Name = "Miso Soup", Quantity = 3, Price = 4.25m }
            };

            Total = 0;
            foreach (var item in BasketItems)
            {
                Total += item.Quantity * item.Price;
            }

            TableNumber = 5;
        }
        public IActionResult OnPost()
        {
            TempData["OrderSuccess"] = "Your order is being prepared.";

            return RedirectToPage(); // Reload the same page
        }

        public class BasketItem
        {
            public string Name { get; set; }
            public int Quantity { get; set; }
            public decimal Price { get; set; }
        }
    }
}
