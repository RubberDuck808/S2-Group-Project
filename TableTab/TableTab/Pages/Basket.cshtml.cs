using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using DTO;

namespace TableTab.Pages
{
    public class BasketModel : PageModel
    {
        public List<BasketItemDTO> BasketItems { get; set; } = new List<BasketItemDTO>();
        public decimal Total { get; set; }
        public int TableNumber { get; set; }

        public void OnGet()
        {
            BasketItems = new List<BasketItemDTO>
            {
                new BasketItemDTO {ItemId = 0, ItemName = "Sushi Platter", ItemPrice = 12.99m, ItemQuantity = 2,}
                // new BasketItem { Name = "Tempura", Quantity = 1, Price = 8.50m },
                // new BasketItem { Name = "Miso Soup", Quantity = 3, Price = 4.25m }
            };

            Total = 0;
            foreach (var item in BasketItems)
            {
                Total += item.ItemQuantity * item.ItemPrice;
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
