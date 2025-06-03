using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Stripe.Checkout;

namespace TableTab.Pages
{
    public class PaymentSuccessModel : PageModel
    {
        public decimal AmountPaid { get; set; }
        public string OrderReference { get; set; }

        private const string BasketSessionKey = "Basket";
        private const string KitchenSessionKey = "KitchenOrder";
        private const string TableOrdersKey = "TableOrders";

        public async Task<IActionResult> OnGetAsync(string session_id)
        {
            if (string.IsNullOrEmpty(session_id))
            {
                return RedirectToPage("/Basket");
            }

            try
            {
                var service = new SessionService();
                var session = await service.GetAsync(session_id);

                if (session.PaymentStatus == "paid")
                {
                    AmountPaid = session.AmountTotal.Value / 100m;
                    OrderReference = session.Id;

                    // ? Just use HttpContext.Session directly
                    HttpContext.Session.Remove(BasketSessionKey);
                    HttpContext.Session.Remove(KitchenSessionKey);
                    HttpContext.Session.Remove(TableOrdersKey);

                    TempData["OrderSuccess"] = "Payment was successful and your basket has been cleared.";
                    return Page();
                }

                TempData["Error"] = "Payment not completed.";
                return RedirectToPage("/Basket");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Could not confirm payment.";
                return RedirectToPage("/Basket");
            }
        }
    }
}
