namespace MedExchange.BAL.Domains.PaymentCustomers.Concretes.Services
{
    public class PaymentCustomersService : IPaymentCustomersService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IEntityUserRepository _entityUsersRepository;
        private readonly IGenericService _genericService;
        private readonly IPaymentCustomersUnitOfWork _paymentCustomersUnitOfWork;
        private readonly ICustomerAdp _customerAdp;

        public PaymentCustomersService(IHttpContextAccessor httpContextAccessor,
            IEntityUserRepository entityUsersRepository,
            IGenericService genericService,
            IPaymentCustomersUnitOfWork paymentCustomersUnitOfWork,
            ICustomerAdp customerAdp)
        {
            _httpContextAccessor = httpContextAccessor;
            _entityUsersRepository = entityUsersRepository;
            _genericService = genericService;
            _paymentCustomersUnitOfWork = paymentCustomersUnitOfWork;
            _customerAdp = customerAdp;
        }

        //create customer with card method
        public async Task<OneOf<Response, PaymentCustomerForCreateDto>> CreateCustomerWithCardAsync(AddStripeCustomer addStripeCustomer, CancellationToken ct)
        {
            var entityUser = await GetEntityUserPaymentMethodAsync();
            var result = await _genericService.CheckRecordExist(_paymentCustomersUnitOfWork, pc => pc.EntityUsersId == entityUser.Id, ResponseMessages.Customer, true);
            if (result is not null) return result;
            //save customer to database
            var createStripeCustomer = await _customerAdp.CreateCustomerAdapter<StripeCustomerFullData>(addStripeCustomer, ct);
            var createdPaymentCustomer = await _paymentCustomersUnitOfWork.CreateAsync(new Common.Entities.PaymentCustomers
            {
                EntityUsersId = entityUser.Id,
                CustomerId = createStripeCustomer.CustomerData.Id,
            });

            return new PaymentCustomerForCreateDto()
            {
                Id = createdPaymentCustomer.Id,
                PaymentMethodId = createStripeCustomer.paymentMethodData.Id,
                EntityUsersId = createdPaymentCustomer.EntityUsersId
            };
        }

        //attach payment method to customer method
        public async Task<OneOf<Response, PaymentMethodDataWithCard>> AttachPaymentMethodToCustomerAsync(
            AttachCardToCustomer attachCardToCustomer, CancellationToken ct)
        {
            var entityUser = await GetEntityUserPaymentMethodAsync();
            var result = await _genericService.CheckRecordExist(_paymentCustomersUnitOfWork, pc => pc.EntityUsersId == entityUser.Id, ResponseMessages.Customer, false);
            if (result is not null) return result;
            var customer = await _paymentCustomersUnitOfWork.GetCustomerByEntityUserIdAsync(entityUser.Id);
            //save customer to database
            var attachStripeCustomer = await _customerAdp.AttachPaymentMethodToCustomerAdapter<PaymentMethodDataWithCard>(attachCardToCustomer, ct);
            return attachStripeCustomer;
        }

        //delete payment method from customer method
        public async Task<OneOf<Response, PaymentMethodDataWithCard>> DeletePaymentMethodFromCustomerAsync(RetriveOrModifyPaymentMethod modifyPaymentMethod,
            CancellationToken ct)
        {
            var entityUser = await GetEntityUserPaymentMethodAsync();
            // check of entity user in PaymentCustomers
            var result = await _genericService.CheckRecordExist(_paymentCustomersUnitOfWork, pc => pc.EntityUsersId == entityUser.Id, ResponseMessages.Customer, false);
            if (result is not null) return result;
            //delete payment method from customer
            var paymentCustomer = await _paymentCustomersUnitOfWork.GetCustomerByEntityUserIdAsync(entityUser.Id);
            var deletePaymentMethod = await _customerAdp.DeletePaymentMethodAdapter<PaymentMethodDataWithCard>(modifyPaymentMethod, ct);
            return deletePaymentMethod;
        }

        //get entity user payment method
        public async Task<EntityUsers> GetEntityUserPaymentMethodAsync()
        {
            //get user from claim
            var userId = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value;
            //get entity id from claim
            var entityId = _httpContextAccessor.HttpContext.User.FindFirst("EntityId").Value;
            //get entity user
            var entityUser = await _entityUsersRepository.GetRecordByExpressionAsync(x => x.EntityId == Guid.Parse(entityId) && x.ApplicationUserId == userId);
            // check of entity user in PaymentCustomers
            return entityUser;
        }
    }
}