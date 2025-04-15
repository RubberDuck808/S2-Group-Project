using Microsoft.AspNetCore.Mvc.RazorPages;
using TableTab.Models;
using System;
using System.Collections.Generic;
using DTO;
using Helpers;
using Microsoft.AspNetCore.Mvc;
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
                KitchenOrder order = new KitchenOrder();
                double itemsPrice = 0;
                for (int y = 0; y < baskets[i].Count; y++)
                {
                    itemsPrice += (double)baskets[i][y].ItemPrice;
                }
                order = KitchenOrder.Create(
                        id: i,
                        totalPrice: itemsPrice,
                        tableNumber: 3,
                        items: baskets[i],
                        orderDate: DateTime.Now.AddMinutes(-10)
                    );
                Orders.Add(order);
            }
        }
        public IActionResult OnPostRemoveItem(int orderId)
        {
            List<List<BasketItemDTO>> baskets = HttpContext.Session.Get<List<List<BasketItemDTO>>>(KitchenSessionKey) ?? new List<List<BasketItemDTO>>();
            List<List<BasketItemDTO>> newOrders = new List<List<BasketItemDTO>>();
            for (int i = 0; i < baskets.Count; i++)
            {
                if (i != orderId)
                {
                    newOrders.Add(baskets[i]);
                }
            }
            HttpContext.Session.Set(KitchenSessionKey, newOrders); // <--- This is the call using the custom extension

            /*for (int i = 0; i < Orders.Count; i++)
            {
                if (Orders[i].Id == orderId)
                {
                    Orders.RemoveAt(i);
                    break;
                }
            }*/
            return RedirectToPage("./Kitchen");
        }
    }
}