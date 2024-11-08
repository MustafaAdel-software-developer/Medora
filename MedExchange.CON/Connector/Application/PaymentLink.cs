using Stripe.Checkout;
using MedExchange.CON.Connector.Contracts;
using Stripe;
using System.Net;

namespace MedExchange.CON.Connector.Application
{
    internal class PaymentLink : IPaymentLink
    {
        private readonly SessionService _sessionService;

        public PaymentLink(SessionService sessionService)
        {
            _sessionService = sessionService;
        }

        //create payment link using checkout session

        public async Task<Session> CreatePaymentLink(List<SessionLineItemOptions> sessionLineItems, string description, string SuccessUrl, string CancelUrl, string captureMethod, string mode, CancellationToken ct)
        {
            try
            {
                var options = new SessionCreateOptions
                {
                    LineItems = sessionLineItems,
                    PaymentIntentData = new SessionPaymentIntentDataOptions
                    {
                        Description = description,
                        CaptureMethod = captureMethod,
                    },
                    Mode = mode,
                    UiMode = "embedded",
                    ReturnUrl = SuccessUrl,
                    RedirectOnCompletion = "if_required"
                };

                return await _sessionService.CreateAsync(options, null, ct);
            }
            catch (StripeException e)
            {
                // Handle Stripe exception or return null/throw the exception as needed
                throw e;
            }
        }

        public async Task<Session?> GetSessionStatus(string sessionId, CancellationToken ct)
        {
            try
            {
                return await _sessionService.GetAsync(sessionId, null, null, ct);
            }
            catch (StripeException e)
            {
                // Handle Stripe exception or return null/throw the exception as needed
               if (e.HttpStatusCode== HttpStatusCode.NotFound)
                {
                    return null;
                }
                else
                {
                    throw e;
                }
            }
        }

        //return payment link using checkout session id
        public async Task<Session> GetPaymentLink(string paymentIntent, CancellationToken ct)
        {
            try
            {
                var options = new SessionListOptions
                {
                    PaymentIntent = paymentIntent
                };

                var sessions = await _sessionService.ListAsync(options, cancellationToken: ct);
                // Filter sessions based on payment intent
                var filteredSessions = sessions.Where(session => session.PaymentIntentId == paymentIntent)
                  .FirstOrDefault();
                return filteredSessions;
            }
            catch (StripeException e)
            {
                // Handle Stripe exception or return null/throw the exception as needed
                throw e;
            }
        }

        //retrive payment link line item using session id
        public async Task<StripeList<LineItem>> GetPaymentLinkLineItem(string sessionId, CancellationToken ct)
        {
            try
            {
                return await _sessionService.ListLineItemsAsync(sessionId, null, null, ct);
            }
            catch (StripeException e)
            {
                // Handle Stripe exception or return null/throw the exception as needed
                throw e;
            }
        }

        public async Task<Session> ExpirePaymentLink(string sessionId, CancellationToken ct)
        {
            try
            {
                return await _sessionService.ExpireAsync(sessionId, null, null, ct);
            }
            catch (StripeException e)
            {
                // Handle Stripe exception or return null/throw the exception as needed
                throw e;
            }
        }

        public async Task<SessionCustomerDetails?> GetPaymentLinkCustomerEmail(string paymentIntent,
            CancellationToken ct)
        {
            try
            {
                var options = new SessionListOptions
                {
                    PaymentIntent = paymentIntent
                };

                var sessions = await _sessionService.ListAsync(options, null, ct);
                // Filter sessions based on payment intent
                var filteredSessions = sessions
                    .FirstOrDefault(session => session.PaymentIntentId == paymentIntent);
                var s = filteredSessions?.CustomerDetails;
                return s;
            }
            catch (StripeException e)
            {
                if (e.HttpStatusCode == HttpStatusCode.NotFound)
                {
                    return null;
                }
                // Handle Stripe exception or return null/throw the exception as needed
                else
                {
                    throw e;
                }
            }
        }
    }
}