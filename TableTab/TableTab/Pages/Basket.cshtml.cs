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

namespace TableTab.Pages
{
    public class BasketModel : PageModel
    {
        private readonly ILogger<BasketModel> _logger;
        private const string BasketSessionKey = "Basket";
        private const string KitchenSessionKey = "KitchenOrder";
        private readonly OrderHubService _orderHub;
        private readonly DBHelper _dbHelper;
        private readonly IHubContext<OrderHubService> _hubContext;
        public BasketModel(ILogger<BasketModel> logger, OrderHubService orderService, DBHelper dbHelper, IHubContext<OrderHubService> hubContext)
        {
            _logger = logger;
            _orderHub = orderService;
            _dbHelper = dbHelper;
            _hubContext = hubContext;
            //_paymentService = paymentService;
        }

        private readonly IPaymentService _paymentService;

        

        // This property will hold the items for display in the view
        public List<Item> BasketItems { get; set; } = new List<Item>();
        public double Total { get; set; }
        public Table CurrentTable { get; set; }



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


            var currentOrderInSession = HttpContext.Session.Get<Order>(BasketSessionKey);

            if (currentOrderInSession != null && currentOrderInSession.Items != null && currentOrderInSession.Items.Any())
            {
                BasketItems = currentOrderInSession.Items;
                Total = BasketItems.Sum(item => item.Price);
            }
            else
            {

                _logger.LogInformation($"Total: {Total} eur");

                // Handle TableNumber if needed (fetch via qr or pass as parameter)
            }
        }

        // --- OnPost (Order Now) ---
        public async Task<IActionResult> OnPost([FromQuery] string? qr) // Made async Task for _orderHub call
        {
            // Retrieve the ENTIRE Order object from session
            var currentOrderInSession = HttpContext.Session.Get<Order>(BasketSessionKey);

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
            // Create the Order object based on the items from the session order
            var order = new Order
            {
                Id = Guid.NewGuid(),
                Table = CurrentTable,
                Items = currentOrderInSession.Items, // Directly use the list of items from the session order
                Status = Status.PENDING,
                OrderDate = DateTime.Now
            };

            // Send the order to the kitchen via SignalR
            await _orderHub.SendOrderToKitchen(_hubContext, order); // Added await

            TempData["OrderSuccess"] = "Your order has been placed and is being prepared!";
            return RedirectToPage(new { qr });
        }

        public IActionResult OnPostCompletePayment([FromQuery] string? qr)
        {
            // 1. Get basket items from session
            var basketItems = HttpContext.Session.Get<List<BasketItemDTO>>(BasketSessionKey)
                             ?? new List<BasketItemDTO>();

            // 2. Validate basket
            if (!basketItems.Any())
            {
                TempData["Error"] = "Your basket is empty";
                return RedirectToPage(new { qr });
            }

            // 3. Calculate total in euros
            var totalEur = basketItems.Sum(item => item.ItemPrice);

            // 4. Convert to cents and validate
            var totalCents = (long)(totalEur * 100); // Convert euros to cents

            if (totalCents < 1) // Stripe requires minimum 1 cent
            {
                TempData["Error"] = "Minimum payment amount is €0.01";
                return RedirectToPage(new { qr });
            }

            try
            {
                // 5. Create Stripe session with amount in cents
                var sessionUrl = _paymentService.CreateCheckoutSession(totalCents, "Restaurant Order");
                return new RedirectResult(sessionUrl);
            }
            catch (StripeException e)
            {
                _logger.LogError(e, "Stripe error");
                TempData["Error"] = $"Payment error: {e.Message}";
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Payment processing failed");
                TempData["Error"] = "Payment system unavailable";
            }

            return RedirectToPage(new { qr });
        }

        // --- OnPostClearBasket ---
        public IActionResult OnPostClearBasket([FromQuery] string? qr)
        {
            // Retrieve the ENTIRE Order object from session
            var currentOrderInSession = HttpContext.Session.Get<Order>(BasketSessionKey);
            List<Item> itemsToClear = currentOrderInSession?.Items ?? new List<Item>(); // Get the items list from the order

            // Clear the basket using the built-in ISession.Remove
            HttpContext.Session.Remove(BasketSessionKey);
            _logger.LogInformation("Basket cleared via ClearBasket button for QR '{QrCode}'. Found {Count} items before clearing.", qr, itemsToClear.Count);
            TempData["OrderMessage"] = "Your basket has been cleared.";

            // Optionally, you can add the cleared items to the kitchen session
            // This stores a List<List<Item>> where each inner list is a cleared basket
            List<List<Item>> baskets = HttpContext.Session.Get<List<List<Item>>>(KitchenSessionKey) ?? new List<List<Item>>();
            baskets.Add(itemsToClear); // Save the list of items from the cleared order
            HttpContext.Session.Set(KitchenSessionKey, baskets); // Store cleared items in the kitchen session

            return RedirectToPage(new { qr });
        }


    }
}