using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;

namespace TableTab.Pages
{
    public class PaymentModel : PageModel
    {
        public List<Order> AllOrders { get; set; } = new List<Order>();
        public decimal GrandTotal { get; set; }

        public void OnGet()
        {
            // In a real app, you would get this from a database or session
            // This is sample data that matches your basket structure
            AllOrders = new List<Order>
            {
                new Order
                {
                    OrderId = 1,
                    OrderDate = DateTime.Now.AddHours(-1),
                    Items = new List<BasketItem>
                    {
                        new BasketItem { Name = "Sushi Platter", Quantity = 2, Price = 12.99m },
                        new BasketItem { Name = "Miso Soup", Quantity = 1, Price = 4.25m }
                    }
                },
                new Order
                {
                    OrderId = 2,
                    OrderDate = DateTime.Now,
                    Items = new List<BasketItem>
                    {
                        new BasketItem { Name = "Tempura", Quantity = 1, Price = 8.50m },
                        new BasketItem { Name = "Green Tea", Quantity = 2, Price = 3.00m }
                    }
                }
            };

            GrandTotal = AllOrders.Sum(o => o.Total);
        }

        public IActionResult OnPost(string Email, string Name, string PaymentMethod)
        {
            // Process payment with Mollie here
            // In a real app, you would:
            // 1. Validate the form
            // 2. Create a Mollie payment request
            // 3. Redirect to Mollie's payment page

            // For now, we'll just simulate a successful payment
            TempData["PaymentSuccess"] = true;

            // In a real app, you would clear all orders for this table
            return RedirectToPage("/PaymentConfirmation");
        }

        public class Order
        {
            public int OrderId { get; set; }
            public DateTime OrderDate { get; set; }
            public List<BasketItem> Items { get; set; } = new List<BasketItem>();
            public decimal Total => Items.Sum(i => i.Price * i.Quantity);
        }

        public class BasketItem
        {
            public string Name { get; set; }
            public int Quantity { get; set; }
            public decimal Price { get; set; }
        }
    }
}
