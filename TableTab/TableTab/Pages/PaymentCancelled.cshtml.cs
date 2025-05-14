using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Stripe;
using System.ComponentModel.DataAnnotations;

namespace TableTab.Pages
{
    public class PaymentCancelledModel : PageModel
    {
        private readonly ILogger<PaymentCancelledModel> _logger;

        [BindProperty(SupportsGet = true)]
        [Display(Name = "Failure Reason")]
        public string Reason { get; set; } = "payment_failed";

        [BindProperty(SupportsGet = true)]
        [Display(Name = "Error Details")]
        public string? StripeError { get; set; }

        [Display(Name = "Attempted Amount")]
        public decimal AttemptedAmount { get; set; }

        [Display(Name = "Table Number")]
        public string TableNumber { get; set; } = "---";

        [Display(Name = "Payment Intent")]
        public string? PaymentIntentId { get; set; }

        public PaymentCancelledModel(ILogger<PaymentCancelledModel> logger)
        {
            _logger = logger;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            PaymentIntentId = Request.Query["payment_intent"];

            if (!string.IsNullOrEmpty(PaymentIntentId))
            {
                try
                {
                    var service = new PaymentIntentService();
                    var paymentIntent = await service.GetAsync(PaymentIntentId);

                    AttemptedAmount = paymentIntent.Amount / 100m;
                    Reason = paymentIntent.LastPaymentError?.Code ?? "payment_failed";
                    StripeError = paymentIntent.LastPaymentError?.Message;

                    if (paymentIntent.Metadata.TryGetValue("table_number", out var tableNum))
                        TableNumber = tableNum;

                    _logger.LogInformation($"Payment failed: {PaymentIntentId}. Reason: {Reason}");
                }
                catch (StripeException ex)
                {
                    _logger.LogError(ex, "Failed to retrieve payment intent {PaymentIntentId}", PaymentIntentId);
                    StripeError = "Could not retrieve payment details";
                }
            }

            return Page();
        }
    }
}