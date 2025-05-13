using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Stripe.Checkout;
using System;

namespace TableTab.Pages
{
    public class PaymentSuccessModel : PageModel
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public decimal AmountPaid { get; set; }
        public string OrderReference { get; set; }
        public List<BasketItemDTO> Items { get; set; } = new();

        

        public PaymentSuccessModel(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<IActionResult> OnGetAsync(string session_id)
        {
            try
            {
                var service = new SessionService();
                var session = await service.GetAsync(session_id);

                // Verify payment was successful
                if (session.PaymentStatus != "paid")
                    return RedirectToPage("/PaymentCancelled");

                AmountPaid = session.AmountTotal.Value / 100m;
                OrderReference = session.Id;

                // Clear the basket after successful payment
                _httpContextAccessor.HttpContext.Session.Remove("Basket");

                return Page();
            }
            catch
            {
                return RedirectToPage("/PaymentCancel");
            }
        }
    }
}