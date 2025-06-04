using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;
using DTO; // Assuming DTO.Status is here, or TableTab.Models.Status
using Microsoft.AspNetCore.Http;
using Helpers;
using TableTab.Models; // For Item, Order, Table
using TableTab.Services;
using TableTab.Data;
using Microsoft.AspNetCore.SignalR; // For OrderHubService
using TableTab.Services;
using Interfaces;
using TableTab.Interfaces;
using Stripe;
using Stripe.Checkout;
using MSSQL;
using Stripe.Climate;
using Services;

namespace TableTab.Pages
{
    public class BasketModel : PageModel
    {
        private readonly ILogger<BasketModel> _logger;
        private const string BasketSessionKey = "Basket";
        private const string KitchenSessionKey = "KitchenOrder";
        private const string TableOrdersKey = "TableOrders"; // store the orders of the table
        private readonly OrderHubService _orderHub;
        private readonly DBHelper _dbHelper;
        private readonly IHubContext<OrderHubService> _hubContext;
        private readonly IPaymentService _paymentService;
        private readonly IngredientManipulationQueries _ingredientManipulator;
        private readonly SaveOrderService _orderService;

        public BasketModel(ILogger<BasketModel> logger, OrderHubService orderService, DBHelper dbHelper, IHubContext<OrderHubService> hubContext, 
            IPaymentService paymentService, IngredientManipulationQueries ingredientManipulator,SaveOrderService orderService1)
        {
            _logger = logger;
            _orderHub = orderService;
            _dbHelper = dbHelper;
            _hubContext = hubContext;
            _paymentService = paymentService;
            _ingredientManipulator = ingredientManipulator;
            _orderService = orderService1;
        }

        // This property will hold the items for display in the view
        public List<Item> BasketItems { get; set; } = new List<Item>();
        public double Total { get; set; }
        public Table CurrentTable { get; set; }

        public List<Models.Order> TableOrders { get; set; } = new List<Models.Order>();

        // --- OnGet ---
        public async Task OnGetAsync()
        {

            if (string.IsNullOrWhiteSpace(IndexModel.Qr))
            {
                return;
            }

            if (IndexModel.Qr != null || CurrentTable == null)
            {
                CurrentTable = await _dbHelper.GetTableByQrCodeAsync(IndexModel.Qr);
            }


            var currentOrderInSession = HttpContext.Session.Get<Models.Order>(BasketSessionKey);

            if (currentOrderInSession != null && currentOrderInSession.Items != null && currentOrderInSession.Items.Any())
            {
                BasketItems = currentOrderInSession.Items;
                Total = BasketItems.Sum(item => item.Price);
            }
            else
            {

                _logger.LogInformation($"Total: {Total} eur");
            }

            TableOrders = HttpContext.Session.Get<List<Models.Order>>(TableOrdersKey) ?? new List<Models.Order>();
        }

        // --- OnPost (Order Now) ---
        public async Task<IActionResult> OnPost([FromQuery] string? qr) // Made async Task for _orderHub call
        {
            // Retrieve the ENTIRE Order object from session
            var currentOrderInSession = HttpContext.Session.Get<Models.Order>(BasketSessionKey);

            if (currentOrderInSession == null || !currentOrderInSession.Items.Any())
            {
                TempData["OrderMessage"] = "Cannot place an empty order.";
                return RedirectToPage(new { qr });
            }

            _logger.LogInformation("Placing order for QR '{QrCode}' with {Count} items.", qr, currentOrderInSession.Items.Count);

            // Clear the session basket after placing the order
            HttpContext.Session.Remove(BasketSessionKey);
            _logger.LogInformation("Basket cleared for session after placing order.");
            CurrentTable = await _dbHelper.GetTableByQrCodeAsync(IndexModel.Qr);
            var order = new Models.Order
            {
                Id = Guid.NewGuid(),
                Table = CurrentTable,
                Items = currentOrderInSession.Items, // Directly use the list of items from the session order
                Status = Status.Pending,
                OrderDate = DateTime.Now
            };

            foreach (var item in order.Items)
            {
                _ingredientManipulator.DeductIngredientsForItem(item.Id);
            }

            // Send the order to the kitchen via SignalR
            await _orderHub.SendOrderToKitchen(_hubContext, order); // Added await

            // Save to table's order history
            var tableOrders = HttpContext.Session.Get<List<Models.Order>>(TableOrdersKey) ?? new List<Models.Order>();
            tableOrders.Add(order);
            HttpContext.Session.Set(TableOrdersKey, tableOrders);

            // Clear current basket
            HttpContext.Session.Remove(BasketSessionKey);
            
            _orderService.SaveOrder(order);
            TempData["OrderSuccess"] = "Your order has been placed and is being prepared!";
            return RedirectToPage(new { qr });
        }

        public IActionResult OnPostRemoveItem(int id)
        {
            var basket = HttpContext.Session.Get<Models.Order>(BasketSessionKey);
            if (basket != null)
            {
                basket.RemoveItem(id);
                HttpContext.Session.Set(BasketSessionKey, basket);
            }

<<<<<<< HEAD
            return RedirectToPage(); // Reload page after removal
=======
            return new OkResult();
>>>>>>> 02357c733e6a9716262d79dc6d37b94aef9eccaf
        }


        public async Task<IActionResult> OnPostCompletePayment([FromQuery] string? qr)
        {
            // Get all orders for this table to calculate total
            var tableOrders = HttpContext.Session.Get<List<Models.Order>>(TableOrdersKey) ?? new List<Models.Order>();

            if (!tableOrders.Any())
            {
                TempData["Error"] = "No orders to pay for";
                return RedirectToPage(new { qr });
            }

            try
            {
                // Calculate total from all orders
                var total = tableOrders.Sum(o => o.Items.Sum(i => i.Price));
                var totalCents = (long)(total * 100);

                var sessionUrl = _paymentService.CreateCheckoutSession(totalCents, "Restaurant Order");

                // Clear all session data after successful payment initiation

<<<<<<< HEAD

=======
                TempData["BasketUpdated"] = true;
>>>>>>> 02357c733e6a9716262d79dc6d37b94aef9eccaf
                return new RedirectResult(sessionUrl);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Payment failed");
                TempData["Error"] = "Payment processing failed";
                return RedirectToPage(new { qr });
            }
        }


        // --- OnPostClearBasket ---
        public IActionResult OnPostClearBasket([FromQuery] string? qr)
        {
            var currentOrderInSession = HttpContext.Session.Get<Models.Order>(BasketSessionKey);
            List<Item> itemsToClear = currentOrderInSession?.Items ?? new List<Item>();

            HttpContext.Session.Remove(BasketSessionKey);

            // Optionally store cleared items
            List<List<Item>> baskets = HttpContext.Session.Get<List<List<Item>>>(KitchenSessionKey) ?? new List<List<Item>>();
            baskets.Add(itemsToClear);
            HttpContext.Session.Set(KitchenSessionKey, baskets);

            TempData["OrderMessage"] = "Your basket has been cleared.";
            return RedirectToPage(new { qr });
        }


    }
}