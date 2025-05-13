//using System.Text.Json;
//using System.Web.Http;
//using DTO;
//using Stripe;
//using Stripe.Checkout;
//using Stripe;
//using Stripe.Checkout;
//using Stripe.Events;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.Logging;

//namespace TableTab.Controllers
//{
//    [Microsoft.AspNetCore.Mvc.Route("webhooks")]
//    [ApiController]
//    public class StripeWebhookController : ControllerBase
//    {
//        private readonly ILogger<StripeWebhookController> _logger;
//        private readonly string _webhookSecret;

//        public StripeWebhookController(IConfiguration configuration,
//                                      ILogger<StripeWebhookController> logger)
//        {
//            _webhookSecret = configuration["Stripe:WebhookSecret"];
//            _logger = logger;
//        }

//        [Microsoft.AspNetCore.Mvc.HttpPost("stripe")]
//        public async Task<IActionResult> StripeWebhook()
//        {
//            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();

//            try
//            {
//                var stripeEvent = EventUtility.ConstructEvent(
//                    json,
//                    Request.Headers["Stripe-Signature"],
//                    _webhookSecret
//                );

//                _logger.LogInformation($"Stripe webhook event: {stripeEvent.Type}");

//                switch (stripeEvent.Type)
//                {
//                    case Stripe.Events.CheckoutSessionCompleted:
//                        var session = stripeEvent.Data.Object as Session;
//                        await HandleCheckoutSessionCompleted(session);
//                        break;

//                    case Events.PaymentIntentSucceeded:
//                        var paymentIntent = stripeEvent.Data.Object as PaymentIntent;
//                        await HandlePaymentSucceeded(paymentIntent);
//                        break;

//                        // Add more event types as needed
//                }

//                return Ok();
//            }
//            catch (StripeException e)
//            {
//                _logger.LogError(e, "Stripe webhook error");
//                return BadRequest();
//            }
//        }

//        private async Task HandleCheckoutSessionCompleted(Session session)
//        {
//            // Implement your business logic here:
//            // - Update order status in database
//            // - Send confirmation email
//            // - Clear basket session
//            _logger.LogInformation($"Payment succeeded for session: {session.Id}");

//            // Example: Access basket items from metadata
//            if (session.Metadata.TryGetValue("basket_items", out var basketItemsJson))
//            {
//                var basketItems = JsonSerializer.Deserialize<List<BasketItemDTO>>(basketItemsJson);
//                // Process items...
//            }
//        }

//        private async Task HandlePaymentSucceeded(PaymentIntent paymentIntent)
//        {
//            // Additional payment success handling
//        }
//    }
//}
