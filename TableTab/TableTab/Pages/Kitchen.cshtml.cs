using Microsoft.AspNetCore.Mvc.RazorPages;
using TableTab.Models;
using DTO;
using Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using MSSQL;
using System.Collections.Generic;
using System.Threading.Tasks;




namespace TableTab.Pages
{
    public class KitchenModel : PageModel
    {
        public List<Order> Orders = new List<Order>();

        private readonly IHubContext<OrderHub> _hubContext;
        private readonly OrderHelper _orderHelper;

        public KitchenModel(IHubContext<OrderHub> hubContext, OrderHelper orderHelper)
        {
            _hubContext = hubContext;
            _orderHelper = orderHelper;
        }

        public async Task OnGetAsync()
        {
            // ✅ Replace session with real DB call
            Orders = await _orderHelper.GetActiveOrdersAsync(); // You'll implement this method
        }

        //public async Task<IActionResult> OnPostServeOrder(int orderId)
        //{
        //    // ✅ Optional: update the database (not just broadcast) if you persist status in DB later
        //    await _hubContext.Clients.All.SendAsync("OrderStatusUpdated", orderId, "SERVED");
        //    return new JsonResult(new { success = true });
        //}

        // ❌ Remove this if you're no longer using session-based orders
        /*public IActionResult OnPostRemoveItem(int orderId)
        {
            // This method is obsolete if you're using a real DB
            return RedirectToPage("./Kitchen");
        }*/
    }
}
