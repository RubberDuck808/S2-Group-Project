using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;

namespace TableTab.Pages
{
    public class BasketModel : PageModel
    {
        // This list will hold the mock data
        public List<BasketItem> BasketItems { get; set; } = new List<BasketItem>();

        // Simulated total and table number
        public decimal Total { get; set; }
        public int TableNumber { get; set; }

        public void OnGet()
        {
            // Mock data for the basket items (simulating the content)
            BasketItems = new List<BasketItem>
            {
                //  new BasketItem { Name = "Sushi Platter", Quantity = 2, Price = 12.99m },
                // new BasketItem { Name = "Tempura", Quantity = 1, Price = 8.50m },
                // new BasketItem { Name = "Miso Soup", Quantity = 3, Price = 4.25m }
            };

            // Calculate the total price based on the mock data
            Total = 0;
            foreach (var item in BasketItems)
            {
                Total += item.Quantity * item.Price;
            }

            // Set a mock table number
            //TableNumber = 5; // Example table number for testing
        }

        public class BasketItem
        {
            public string Name { get; set; }
            public int Quantity { get; set; }
            public decimal Price { get; set; }
        }
    }
}
