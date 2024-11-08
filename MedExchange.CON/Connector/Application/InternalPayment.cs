using MedExchange.CON.Connector.Contracts;
using Stripe;
using System.Xml.Linq;

namespace MedExchange.CON.Connector.Application
{
    public class InternalPayment : IInternalPayment
    {
        private readonly PaymentIntentService _paymentIntentService;
        private readonly CustomerService _customerService;
        private readonly PaymentIntentCaptureOptions _paymentIntentCaptureOptions;
        private readonly RefundService _refundService;

        public InternalPayment(
            PaymentIntentService paymentIntentService,
            CustomerService customerService,
            PaymentIntentCaptureOptions paymentIntentCaptureOptions,
            RefundService refundService
            )

        {
            _paymentIntentService = paymentIntentService;
            _customerService = customerService;
            _paymentIntentCaptureOptions = paymentIntentCaptureOptions;
            _refundService = refundService;
        }

        public async Task<PaymentIntent> AddStripePaymentAsync(string customerID, decimal amount, string currency, string receiptEmail, string description, string url, string CaptureMethod, string paymentMethodId, string name, string email, string requestKey, CancellationToken ct)
        {
            var options = new PaymentIntentCreateOptions
            {
                Amount = (long)(amount * 100),
                Currency = currency,
                PaymentMethod = paymentMethodId,
                CaptureMethod = CaptureMethod,
                Customer = customerID,
                ReceiptEmail = receiptEmail,
                Description = description,
                Confirm = true,
                ReturnUrl = url, // Replace with your success URL
                SetupFutureUsage = "off_session",

                //insert name and email in metadata
                Metadata = new Dictionary<string, string>
               {
                    { "name", name },
                    { "email", email },
                    {"requestKey",requestKey}
                },
                //add charge billing details
            };
            return await _paymentIntentService.CreateAsync(options, null, ct);

            // Retrieve the PaymentIntent ID and other relevant details from createdPaymentIntent
        }

        public async Task<PaymentIntent> CancelStripePaymentIntent(string intentID, CancellationToken ct)
        {
            return await _paymentIntentService.CancelAsync(intentID, null, null, ct);
        }

        public async Task<PaymentIntent> CaptureStripePayment(string intentID, CancellationToken ct)
        {
            try
            {
                return await _paymentIntentService.CaptureAsync(intentID, _paymentIntentCaptureOptions, null, ct);
            }
            catch (StripeException e)
            {
                // Handle Stripe exception or return null/throw the exception as needed
                throw e;
            }
        }

        //refund the payment
        public async Task<Refund> RefundStripePayment(string intentID, long? amount, CancellationToken ct)
        {
            try
            {
                var refundOptions = amount != null && amount > 0 ? new RefundCreateOptions
                {
                    PaymentIntent = intentID,
                    Amount = amount
                } : new RefundCreateOptions
                {
                    PaymentIntent = intentID
                };
                return await _refundService.CreateAsync(refundOptions, null, ct);
            }
            catch (StripeException e)
            {
                // Handle Stripe exception or return null/throw the exception as needed
                throw e;
            }
        }

        // Retrieve the PaymentIntent details by PaymentIntent ID
        public async Task<PaymentIntent> GetStripePaymentIntent(string intentID, CancellationToken ct)
        {
            return await _paymentIntentService.GetAsync(intentID, null, null, ct);
        }

        //search for charge id by intent id
        private async Task<StripeSearchResult<PaymentIntent>> GetStripeCharge(bool stripeSearchActive, string stripeSearchName, CancellationToken ct)
        {
            var options = new PaymentIntentSearchOptions
            {
                Query = $"active:'{stripeSearchActive}' AND payment_intent:'{stripeSearchName}'",
            };

            return await _paymentIntentService.SearchAsync(options, null, ct);
        }
    }
}