namespace MedExchange.BAL.Domains.CardInfos.Concretes.Services
{
    public class CardInfosService : ICardInfosService
    {
        private readonly ICardInfosUnitOfWork _cardInfosUnitOfWork;
        private readonly StripeSettings _stripeSettings;
        private readonly IGenericService _genericService;
        private readonly IEntityUnitOfWork _entityUnitOfWork;
        private readonly ICurrentUser _currentUser;

        public CardInfosService(ICardInfosUnitOfWork cardInfosUnitOfWork, IOptions<StripeSettings> stripeSettings,
            IGenericService genericeService, IEntityUnitOfWork entityUnitOfWork, ICurrentUser currentUser)
        {
            _cardInfosUnitOfWork = cardInfosUnitOfWork;
            _stripeSettings = stripeSettings.Value;
            _genericService = genericeService;
            _entityUnitOfWork = entityUnitOfWork;
            StripeConfiguration.ApiKey = _stripeSettings.SecretKey;
            _currentUser = currentUser;
        }

        public async Task<OneOf<CardInfosForReadDto, Response>> CreateCardAsync(Guid entityId, CardInfosForCreateDto cardDto)
        {
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            if (entityId != tokenEntityId)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);
            var result = await _genericService.CheckRecordExist(_entityUnitOfWork, e => e.Id == entityId, ResponseMessages.Entity, false);
            if (result is not null) return result;

            bool uniqueCard = await CheckCardIsUnique(entityId, cardDto);
            if (!uniqueCard) return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.ExistingCard);
            var token = await CreateCardTokenUsingStripe(cardDto);
            string cardToken = token.Id;

            var customerOptions = new CustomerCreateOptions
            {
                Source = cardToken,
            };

            var customerService = new CustomerService();
            Customer customer = customerService.Create(customerOptions);

            var card = new Common.Entities.CardInfos();
            card.EntityId = entityId;
            card.StripeCustomerId = customer.Id;
            card.CardHolderName = cardDto.CardHolderName;

            var createdCard = await _cardInfosUnitOfWork.CreateAsync(card);

            return createdCard.Adapt<CardInfosForReadDto>();
        }

        public async Task<OneOf<List<CardInfosForReadDto>, Response>> GetCardsAsync(Guid entityId)
        {
            var result = await _genericService.CheckRecordExist(_entityUnitOfWork, e => e.Id == entityId, ResponseMessages.Entity, false);
            if (result is not null) return result;

            var cards = await _cardInfosUnitOfWork.GetCards(entityId);
            var cardsReadDto = cards.Adapt<List<CardInfosForReadDto>>();

            var paymentMethodService = new PaymentMethodService();

            foreach (var cardDto in cardsReadDto)
            {
                var paymentMethodListOptions = new PaymentMethodListOptions
                {
                    Customer = cardDto.StripeCustomerId,
                    Type = "card",
                };

                var paymentMethods = paymentMethodService.List(paymentMethodListOptions);
                var firstPaymentMethod = paymentMethods.Data.FirstOrDefault();

                if (firstPaymentMethod != null)
                {
                    cardDto.ExpiryMonth = (int)firstPaymentMethod.Card.ExpMonth;
                    cardDto.CardNumber = $"**** **** **** {firstPaymentMethod.Card.Last4}";
                    cardDto.ExpiryYear = (int)firstPaymentMethod.Card.ExpYear;
                    cardDto.Brand = firstPaymentMethod.Card.Brand;
                }
            }

            return cardsReadDto;
        }

        private async Task<bool> CheckCardIsUnique(Guid entityId, CardInfosForCreateDto cardDto)
        {
            var cards = await _cardInfosUnitOfWork.ReadRecordsByExpressionAsync(c => c.EntityId == entityId);
            foreach (var card in cards)
            {
                var paymentMethodListOptions = new PaymentMethodListOptions
                {
                    Customer = card.StripeCustomerId,
                    Type = "card",
                };
                var paymentMethodService = new PaymentMethodService();
                var paymentMethods = paymentMethodService.List(paymentMethodListOptions);
                var firstPaymentMethod = paymentMethods.Data.FirstOrDefault();
                var existingCard = firstPaymentMethod.Card;
                if (existingCard.Last4 == cardDto.CardNumber[^4..] && existingCard.ExpYear == cardDto.ExpiryYear) return false;
                if (existingCard.Last4 == cardDto.CardNumber[^4..] && existingCard.ExpYear < cardDto.ExpiryYear) await _cardInfosUnitOfWork.DeleteAsync(card.Id);
            }
            return true;
        }

        private async Task<Token> CreateCardTokenUsingStripe(CardInfosForCreateDto cardDto)
        {
            var options = new TokenCreateOptions
            {
                Card = new TokenCardOptions
                {
                    Number = cardDto.CardNumber,
                    ExpMonth = cardDto.ExpiryMonth.ToString(),
                    ExpYear = cardDto.ExpiryYear.ToString(),
                    Cvc = cardDto.CVV
                },
            };

            var service = new TokenService();
            var token = service.Create(options);

            return token;
        }
    }
}