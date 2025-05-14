using Microsoft.AspNetCore.Mvc.RazorPages;
using TableTab.Models;
using System;
using System.Collections.Generic;
using DTO;
using Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace TableTab.Pages
{
    [Authorize(Roles = "Admin")]
    [Authorize(Roles = "Chef")]
    public class KitchenModel : PageModel
    {
        private const string KitchenSessionKey = "KitchenOrder"; 

        public List<KitchenOrder> Orders = new List<KitchenOrder>();
        public void OnGet()
        {
            List<List<BasketItemDTO>> baskets = HttpContext.Session.Get<List<List<BasketItemDTO>>>(KitchenSessionKey) ?? new List<List<BasketItemDTO>>();


            for (int i = 0; i < baskets.Count; i++)
            {
                KitchenOrder order = new KitchenOrder();
                double itemsPrice = 0;

                
                var grouped = baskets[i]
                    .GroupBy(item => item.ItemName)
                    .Select(group => new
                    {
                        Name = group.Key,
                        Quantity = group.Count(),
                        FirstItem = group.First()

                    });

                List<BasketItemDTO> groupedItems = new List<BasketItemDTO>();

                foreach(var group in grouped)
{
                    itemsPrice += (double)group.FirstItem.ItemPrice * group.Quantity;

                    groupedItems.Add(new BasketItemDTO(
                        group.FirstItem.ItemId,
                        group.FirstItem.ItemName,
                        group.FirstItem.ItemPrice,
                        group.Quantity
                    ));
                }

                int offset = (baskets.Count - 1 - i) * 30;
                order = KitchenOrder.Create(
                    id: i,
                    totalPrice: itemsPrice,
                    tableNumber: 3,
                    items: groupedItems,
                    orderDate: DateTime.Now.AddSeconds(-offset)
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