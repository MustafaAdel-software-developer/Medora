namespace MedExchange.BAL.Domains.PaymentCustomers.Contracts.Services
{
    public interface IPaymentCustomersService
    {
        public Task<OneOf<Response, PaymentCustomerForCreateDto>> CreateCustomerWithCardAsync(AddStripeCustomer addStripeCustomer,
             CancellationToken ct);

        public Task<OneOf<Response, PaymentMethodDataWithCard>> AttachPaymentMethodToCustomerAsync(
             AttachCardToCustomer attachCardToCustomer, CancellationToken ct);

        public Task<OneOf<Response, PaymentMethodDataWithCard>> DeletePaymentMethodFromCustomerAsync(
             RetriveOrModifyPaymentMethod modifyPaymentMethod,
             CancellationToken ct);

        public Task<EntityUsers> GetEntityUserPaymentMethodAsync();
    }
}