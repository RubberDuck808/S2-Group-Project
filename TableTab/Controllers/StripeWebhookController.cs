using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Stripe;
using Stripe.Checkout;

namespace TableTab.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StripeWebhookController : ControllerBase
    {
        private const string BasketSessionKey = "Basket";
        private const string KitchenSessionKey = "KitchenOrder";
        private const string TableOrdersKey = "TableOrders";
        private readonly ILogger<StripeWebhookController> _logger;

        // Your Stripe webhook secret from Stripe dashboard
        private const string webhookSecret = "whsec_...";

        public StripeWebhookController(ILogger<StripeWebhookController> logger)
        {
            _logger = logger;
        }

        [HttpPost]
        public IActionResult Post()
        {
            var json = new StreamReader(HttpContext.Request.Body).ReadToEnd();

            Stripe.Event stripeEvent;

            try
            {
                stripeEvent = EventUtility.ConstructEvent(
                    json,
                    Request.Headers["Stripe-Signature"],
                    webhookSecret
                );
            }
            catch (StripeException e)
            {
                _logger.LogError("Stripe webhook error: {Message}", e.Message);
                return BadRequest();
            }

            if (stripeEvent.Type == Stripe.Events.CheckoutSessionCompleted)
            {
                var session = stripeEvent.Data.Object as Stripe.Checkout.Session;

                _logger.LogInformation($"Payment succeeded for session: {session.Id}");

                // TODO: Your logic here when payment succeeded, e.g.
                // - Update order status in database
                // - Clear session/order cache
                HttpContext.Session.Remove(BasketSessionKey);
                HttpContext.Session.Remove(TableOrdersKey);
                HttpContext.Session.Remove(KitchenSessionKey);
            }
            else
            {
                _logger.LogInformation($"Unhandled event type: {stripeEvent.Type}");
            }

            return Ok();
        }
    }
}
