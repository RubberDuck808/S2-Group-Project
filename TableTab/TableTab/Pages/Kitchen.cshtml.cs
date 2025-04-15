using Microsoft.AspNetCore.Mvc.RazorPages;
using TableTab.Models;
using System;
using System.Collections.Generic;
using DTO;
using Helpers;
namespace TableTab.Pages
{
    public class KitchenModel : PageModel
    {
        private const string KitchenSessionKey = "KitchenOrder"; // Define a constant key

        public List<KitchenOrder> Orders = new List<KitchenOrder>();
        public void OnGet()
        {
            List<List<BasketItemDTO>> baskets = HttpContext.Session.Get<List<List<BasketItemDTO>>>(KitchenSessionKey) ?? new List<List<BasketItemDTO>>();

            for (int i = 0; i < baskets.Count; i++)
            {
                KitchenOrder order = KitchenOrder.Create(
                    id: 1,
                    totalPrice: 40.00,
                    tableNumber: 3,
                    items: baskets[i],
                    orderDate: DateTime.Now.AddMinutes(-10)
                );
                Orders.Add(order);
            }
            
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