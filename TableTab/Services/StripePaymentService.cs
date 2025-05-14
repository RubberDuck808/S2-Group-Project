using DTO;
using Helpers;
using Interfaces;
using Microsoft.AspNetCore.Http;
using Stripe.Checkout;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TableTab.Interfaces;

namespace TableTab.Services
{
    public class StripePaymentService : IPaymentService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public StripePaymentService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string CreateCheckoutSession(long amountInCents, string description)
        {
            var request = _httpContextAccessor.HttpContext.Request;
            var baseUrl = $"{request.Scheme}://{request.Host}";

            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>
        {
            new SessionLineItemOptions
            {
                PriceData = new SessionLineItemPriceDataOptions
                {
                    UnitAmount = amountInCents, // Use the amount in cents directly
                    Currency = "eur",
                    ProductData = new SessionLineItemPriceDataProductDataOptions
                    {
                        Name = description
                    }
                },
                Quantity = 1
            }
        },
                Mode = "payment",
                SuccessUrl = $"{baseUrl}/PaymentSuccsess?session_id={{CHECKOUT_SESSION_ID}}",
                CancelUrl = $"{baseUrl}/PaymentCancelled"
            };

            var service = new SessionService();
            var session = service.Create(options);
            return session.Url;
        }
    }
}
