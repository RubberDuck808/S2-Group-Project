using Microsoft.AspNetCore.Mvc.RazorPages;
using TableTab.Models;
using System;
using System.Collections.Generic;

namespace TableTab.Pages
{
    public class KitchenModel : PageModel
    {
        public List<KitchenOrder> Orders = new List<KitchenOrder>();

        public void OnGet()
        {
            /*Orders = new List<KitchenOrder>
            {
                KitchenOrder.Create(
                    id: 1,
                    totalPrice: 40.00,
                    tableNumber: 3,
                    items: new List<Item> { "Margherita Pizza", "Sparkling Water" },
                    orderDate: DateTime.Now.AddMinutes(-10)
                ),
                KitchenOrder.Create(
                    id: 2,
                    totalPrice: 25.50,
                    tableNumber: 5,
                    items: new List<Item> { "Caesar Salad", "Iced Tea" },
                    orderDate: DateTime.Now.AddMinutes(-5)
                ),
                KitchenOrder.Create(
                    id: 3,
                    totalPrice: 32.75,
                    tableNumber: 2,
                    items: new List<Item> { "Pasta Carbonara", "Garlic Bread", "Red Wine" },
                    orderDate: DateTime.Now
                )
            };*/

        }
    }
}