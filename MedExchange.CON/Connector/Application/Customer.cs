using MedExchange.CON.Connector.Contracts;
using MedExchange.CON.CustomReturns;
using MedExchange.CON.CustomReturns;
using Stripe;

namespace MedExchange.CON.Connector.Application
{
    internal class Customer : Icustomer
    {
        private readonly CustomerService _customerService;
        private readonly PaymentMethodService _paymentMethodService;

        public Customer(CustomerService customerService, PaymentMethodService paymentMethodService, ChargeService chargeService)
        {
            _customerService = customerService;
            _paymentMethodService = paymentMethodService;
        }

        public async Task<CustomerWithPaymentMethod> AddStripeCustomerAsync(string name, string cardNumber, long expYear, long expMonth, string cvc, string email, string type, CancellationToken ct)
        {
            // Set Stripe Token options based on customer data
            var paymentMethodCreateOption = new PaymentMethodCreateOptions
            {
                //make this payment method default  method  for customer

                Type = type,
                Card = new PaymentMethodCardOptions
                {
                    Number = cardNumber,
                    ExpYear = expYear,
                    ExpMonth = expMonth,
                    Cvc = cvc,
                },
                BillingDetails = new PaymentMethodBillingDetailsOptions()
                {
                    Name = name,
                    Email = email
                }
            };

            // Create new Stripe Token
            var paymentMethod = await _paymentMethodService.CreateAsync(paymentMethodCreateOption, null, ct);

            // Set Customer options using
            CustomerCreateOptions customerOptions = new CustomerCreateOptions
            {
                Name = name,
                Email = email,
                PaymentMethod = paymentMethod.Id,
                InvoiceSettings = new CustomerInvoiceSettingsOptions
                {
                    DefaultPaymentMethod = paymentMethod.Id
                },
            };

            // Create customer at Stripe
            var customer = await _customerService.CreateAsync(customerOptions, null, ct);
            // Add payment method ID to the customer object
            return new CustomerWithPaymentMethod()
            {
                Customer = customer,
                PaymentMethod = paymentMethod
            };

            // Return the created customer at stripe
            //return new StripeCustomer(createdCustomer.Name, createdCustomer.Email, createdCustomer.Id);
        }

        //create a new token card for existing customer
        public async Task<Stripe.PaymentMethod> AttachNewCardToUser(string customerId, string cardNumber, long expYear, long expMonth, string cvc, string type, CancellationToken ct)
        {
            try
            {
                var paymentMethodCreateOption = new PaymentMethodCreateOptions
                {
                    Type = type,
                    Card = new PaymentMethodCardOptions
                    {
                        Number = cardNumber,
                        ExpYear = expYear,
                        ExpMonth = expMonth,
                        Cvc = cvc,
                    },
                };
                var paymentMethod = await _paymentMethodService.CreateAsync(paymentMethodCreateOption, null, ct);

                var attachOptions = new PaymentMethodAttachOptions
                {
                    Customer = customerId
                };

                return await _paymentMethodService.AttachAsync(paymentMethod.Id, attachOptions, null, ct);
            }
            catch (StripeException e)
            {
                // Handle Stripe exception or log the error
                throw e;
            }
        }

        //list customer payment methods
        public async Task<PaymentMethodsWithCard> ListCustomerPaymentMethods(string customerId, string type, CancellationToken ct)
        {
            try
            {
                var paymentMethodListOptions = new PaymentMethodListOptions
                {
                    Customer = customerId,
                    Type = type,
                };
                var paymentMethods = await _paymentMethodService.ListAsync(paymentMethodListOptions, null, ct);
                //get list of cards for customer from payment methods
                var card = paymentMethods.Select(x => x.Card).ToList();
                //get Data of payment method object

                return new PaymentMethodsWithCard()
                {
                    PaymentMethod = paymentMethods.Data,
                    Card = card
                };
            }
            catch (StripeException e)
            {
                // Handle Stripe exception or log the error
                throw e;
            }
        }

        //delete customer payment method
        public async Task<Stripe.PaymentMethod> DeleteCustomerPaymentMethod(string paymentMethodId, CancellationToken ct)
        {
            try
            {
                return await _paymentMethodService.DetachAsync(paymentMethodId, null, null, ct);
            }
            catch (StripeException e)
            {
                // Handle Stripe exception or log the error
                throw e;
            }
        }

        //update customer payment method
        public async Task<Stripe.PaymentMethod> UpdateCustomerPaymentMethod(string paymentMethodId, string cardNumber, long expYear, long expMonth, string cvc, CancellationToken ct)
        {
            try
            {
                var paymentMethodUpdateOptions = new PaymentMethodUpdateOptions
                {
                    Card = new PaymentMethodCardOptions
                    {
                        Number = cardNumber,
                        ExpYear = expYear,
                        ExpMonth = expMonth,
                        Cvc = cvc,
                    },
                };
                return await _paymentMethodService.UpdateAsync(paymentMethodId, paymentMethodUpdateOptions, null, ct);
            }
            catch (StripeException e)
            {
                // Handle Stripe exception or log the error
                throw e;
            }
        }

        //retrieve customer payment method
        public async Task<Stripe.PaymentMethod> RetrieveCustomerPaymentMethod(string paymentMethodId, CancellationToken ct)
        {
            try
            {
                return await _paymentMethodService.GetAsync(paymentMethodId, null, null, ct);
            }
            catch (StripeException e)
            {
                // Handle Stripe exception or log the error
                throw e;
            }
        }
    }
}