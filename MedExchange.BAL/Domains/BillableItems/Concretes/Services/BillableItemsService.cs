namespace MedExchange.BAL.Domains.BillableItem.Concretes.Services
{
    public class BillableItemsService : IBillableItemsService
    {
        private readonly IBillableItemsUnitOfWork _billableItemsUnitOfWork;
        private readonly IOrderBillableItemsUnitOfWork _orderBillableItemsUnitOfWork;
        private readonly IGenericService _genericService;
        private readonly IEntityUnitOfWork _entityUnitOfWork;
        private readonly ICptCodesUnitOfWork _cptCodesUnitOfWork;
        private readonly IServicesUnitOfWork _servicesUnitOfWork;
        private readonly ICurrentUser _currentUser;
        private readonly IProductAdp _productAdp;
        private readonly IBaseUnitOfWork<GlobalInfo> _globalInfoUnitOfWork;
        private readonly IBaseUnitOfWork<ServiceBillableItems> _serviceBillableItemsUnitOfWork;
        private readonly IBillableItemsHistoryUnitOfWork _billableItemsHistoryUnitOfWork;

        public BillableItemsService(IBillableItemsUnitOfWork billableItemsUnitOfWork, IGenericService genericService, IBillableItemsHistoryUnitOfWork billableItemsHistoryUnitOfWork,
          IEntityUnitOfWork entityUnitOfWork, ICptCodesUnitOfWork cptCodesUnitOfWork, IServicesUnitOfWork servicesUnitOfWork,
            ICurrentUser currentUser, IProductAdp productAdp, IOrderBillableItemsUnitOfWork orderBillableItemsUnitOfWork, IBaseUnitOfWork<GlobalInfo> globalInfoUnitOfWork, IBaseUnitOfWork<ServiceBillableItems> serviceBillableItemsUnitOfWork)
        {
            _billableItemsUnitOfWork = billableItemsUnitOfWork;
            _genericService = genericService;
            _entityUnitOfWork = entityUnitOfWork;
            _cptCodesUnitOfWork = cptCodesUnitOfWork;
            _servicesUnitOfWork = servicesUnitOfWork;
            _currentUser = currentUser;
            _productAdp = productAdp;
            _orderBillableItemsUnitOfWork = orderBillableItemsUnitOfWork;
            _globalInfoUnitOfWork = globalInfoUnitOfWork;
            _serviceBillableItemsUnitOfWork = serviceBillableItemsUnitOfWork;
            _billableItemsHistoryUnitOfWork = billableItemsHistoryUnitOfWork;
        }

        private async Task<Response?> ValidateChargeLimitAsync(Guid entityId, decimal chargeAmount, int defaultUnits, Classification type)
        {
            var entityFeeDetails = await _entityUnitOfWork.GetSelectedColumnsByCondition(
                e => e.Id == entityId,
                e => new PracticeChargeDto
                {
                    Fees = e.Fees,
                    SupplyFees = e.SupplyFees,
                    ServiceChargeCapacity = e.ServiceChargeCapacity
                }
            );

            if (entityFeeDetails?.Fees != 0)
            {
                var chargeLimit = entityFeeDetails.ServiceChargeCapacity / 
                    ((type == Classification.ServiceBillableItem ? entityFeeDetails.Fees : entityFeeDetails.SupplyFees) / 100);

                var totalCharge = chargeAmount * defaultUnits;

                if (totalCharge > chargeLimit)
                {
                    var supportInfo = await _genericService.GetGlobalInfo();
                    if (supportInfo is not null)
                    {
                        var technicalSupportPhoneNumber = FormatPhoneNumber(supportInfo.TechnicalSupportPhoneNumber);
                        var customerAdvocacyPhoneNumber = FormatPhoneNumber(supportInfo.CustomerAdvocacyPhoneNumber);
                        string MedExchangeCorporateAddress = supportInfo.MedExchangeCorporateAddress.ToString();


                        return await _genericService.CreateResponse(
                            ResponseMessages.Error,
                            string.Format(
                                ResponseMessages.ChargeLimitExceeded,
                                Math.Round(chargeLimit, 2) + (type == Classification.ServiceBillableItem ? "" : " (Supply Item)"),
                                technicalSupportPhoneNumber,
                                supportInfo.SupportEmail,
                                supportInfo.SupportUrl,
                                customerAdvocacyPhoneNumber,
                                MedExchangeCorporateAddress
                            )
                        );
                    }

                    return await _genericService.CreateResponse(
                        ResponseMessages.Error,
                        ResponseMessages.ChargeLimitExceededWithNoData
                    );
                }
            }

            return null;
        }


        public async Task<OneOf<BillableItemsForReadDto, Response>> CreateBillableItem(BillableItemsForCreateDto dto)
        {
            // Validations
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            if (dto.EntityId != tokenEntityId)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);

            var entityResult = await _genericService.CheckRecordExist(
                _entityUnitOfWork,
                e => e.Id == dto.EntityId && !e.IsHidden,
                null,
                false
            );
            if (entityResult is not null)
                return entityResult;

            // Check for duplicate billable item by HCPCS, modifiers, etc.
            var uniqueIndexCheck = await _genericService.CheckRecordExist(
                _billableItemsUnitOfWork,
                bi =>
                    bi.Hcpcs == dto.Hcpcs &&
                    bi.Mod1 == dto.Mod1 &&
                    bi.Mod2 == dto.Mod2 &&
                    bi.Mod3 == dto.Mod3 &&
                    bi.Mod4 == dto.Mod4 &&
                    bi.EntityId == dto.EntityId &&
                    bi.AttributeType == dto.AttributeType &&
                    bi.AttributeTypeValue == dto.AttributeTypeValue,
                null,
                false
            );
            if (uniqueIndexCheck is null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.DuplicateBillableItemRecord);

            // Check CPT Code validity (if provided)
            if (dto.CptCodeId != Guid.Empty)
            {
                var cptResult = await _genericService.CheckRecordExist(
                    _cptCodesUnitOfWork,
                    e => e.Id == dto.CptCodeId,
                    null,
                    false
                );
                if (cptResult is not null)
                    return cptResult;
            }

            // Enforce charge limit based on entity fees/capacity
            var chargeLimitValidation = await ValidateChargeLimitAsync(tokenEntityId, dto.ChargeAmount, dto.DefaultUnits, dto.Classification);
            if (chargeLimitValidation is not null)
                return chargeLimitValidation;

            // Normalize CPT Code Id if not provided
            if (dto.CptCodeId == Guid.Empty)
                dto.CptCodeId = null;

            // Create Billable Item and return DTO
            var createBillableItem = await _billableItemsUnitOfWork.CreateAsync(dto.Adapt<BillableItems>());
            var cptCode = await _billableItemsUnitOfWork.GetSelectedColumnsByCondition(
                bi => bi.Id == createBillableItem.Id,
                bi => bi.CptCode
            );
            var billableDto = createBillableItem.Adapt<BillableItemsForReadDto>();
            billableDto.CptCode = cptCode.Adapt<CptCodesForReadDto>();

            if (createBillableItem is not null)
            {
                var history = createBillableItem.Adapt<BillableItemsHistory>();
                history.Id = Guid.NewGuid();
                history.BillableItemId = createBillableItem.Id;
                history.IsCurrent = true;
                await _billableItemsHistoryUnitOfWork.CreateAsync(history);
            }

            return billableDto;
        }

        public async Task<OneOf<List<ItemInServicesDto>, Response>> CheckServicesAttachedToBillableItemsTask(Guid id)
        {
            var entityId = Guid.Parse(_currentUser.GetEntityId());
            var checkAuthorizedRec = await _billableItemsUnitOfWork
                .IsRecordExistByExpressionAsync(b => b.Id == id && b.EntityId == entityId);
            if (!checkAuthorizedRec)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);
            var entityServices = await _servicesUnitOfWork.ReadRecordsByExpressionAsync(s => s.EntityId == entityId);
            var billablesInServices = new List<ItemInServicesDto>();
            if (entityServices is not null)
            {
                foreach (var entityService in entityServices)
                {
                    if (entityService.ServiceJson is not null && entityService.ServiceJson.Contains(id.ToString()))
                    {
                        var billableInService = new ItemInServicesDto();
                        billableInService.Name = entityService.Name;
                        billableInService.Id = entityService.Id;
                        billableInService.IsTemplate = entityService.IsTemplate;
                        billableInService.Description = entityService.Description;
                        billablesInServices.Add(billableInService);
                    }
                }
            }
            if (billablesInServices.Count > 0)
                return billablesInServices;
            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Success);
        }

        public async Task<OneOf<List<BillableItemsForReadDto>, Response>> GetAllBillableItems(Guid entityId, SieveModel sieveModel, List<Guid>? ids, bool isExcept)
        {
            var entityIdFromToken = Guid.Parse(_currentUser.GetEntityId());
            if (entityIdFromToken != entityId)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);
            var result = await _genericService.CheckRecordExist(_entityUnitOfWork, e => e.Id == entityId && !e.IsHidden, null, false);
            if (result is not null)
                return result;
            return await _billableItemsUnitOfWork.GetAllBillableItems(entityId, sieveModel, ids, isExcept);
        }

        public async Task<OneOf<List<BillableItemsForReadDto>, Response>> GetBillableItemsForOrderingProviders(Guid serviceId)
        {
            var result = await _genericService.CheckRecordExist(_servicesUnitOfWork, e => e.Id == serviceId && e.IsPublished && e.IsEnabled, null, false);
            if (result is not null)
                return result;
            var serviceBillableItems = await _serviceBillableItemsUnitOfWork.GetSelectedColumnsByConditionToListAsync(
                sb => sb.ServiceId == serviceId,
                bi => new BillableItemsForReadDto
                {
                    Id = bi.BillableItems.Id,
                    AttributeType = bi.BillableItems.AttributeType,
                    Classification = bi.BillableItems.Classification,
                    AttributeTypeValue = bi.BillableItems.AttributeTypeValue,
                    ChargeAmount = bi.BillableItems.ChargeAmount,
                    ShortDescription = bi.BillableItems.ShortDescription,
                    LongDescription = bi.BillableItems.LongDescription,
                    Description = bi.BillableItems.Description,
                    Hcpcs = bi.BillableItems.Hcpcs,
                    Mod1 = bi.BillableItems.Mod1,
                    Mod2 = bi.BillableItems.Mod2,
                    Mod3 = bi.BillableItems.Mod3,
                    Mod4 = bi.BillableItems.Mod4,
                    DefaultUnits = bi.BillableItems.DefaultUnits,
                    IsEnabled = bi.BillableItems.IsEnabled,
                    CptCode = bi.BillableItems.CptCode != null ? new CptCodesForReadDto
                    {
                        Id = bi.BillableItems.CptCode.Id,
                        CPTCode = bi.BillableItems.CptCode.CPTCode,
                        CriticalMod = bi.BillableItems.CptCode.CriticalMod,
                        Description = bi.BillableItems.CptCode.Description,
                        FriendlyFull = bi.BillableItems.CptCode.FriendlyFull,
                        FriendlyShort = bi.BillableItems.CptCode.FriendlyShort
                    } : null
                });
            return serviceBillableItems;
        }

        public async Task<OneOf<List<BillableItemsChargeReadDto>, Response>> GetBillableItemsByIds(List<Guid> itemsIds)
        {
            var result = await _billableItemsUnitOfWork.CheckIdsExistAsync(itemsIds);
            if (!result) return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.BillableItems));

            var billableItems = await _billableItemsUnitOfWork.ReadRecordsByExpressionAsync(b => itemsIds.Contains(b.Id));
            return billableItems.Adapt<List<BillableItemsChargeReadDto>>();
        }

        public async Task<Response> UpdateServicesMinAndMaxValues(Guid id, BillableItemsForUpdateDto dto)
        {
            // Validations
            var entityIdFromToken = Guid.Parse(_currentUser.GetEntityId());

            var entityRecordCheck = await _billableItemsUnitOfWork
                .IsRecordExistByExpressionAsync(b => b.Id == id && b.EntityId == entityIdFromToken);
            if (!entityRecordCheck)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);

            // Get the EntityId for the current billable item
            var billableItemEntityId = await _billableItemsUnitOfWork.GetSelectedColumnsByCondition(bi => bi.Id == id, bi => bi.EntityId);

            // Ensure the unique combination of fields doesn't already exist (excluding this record)
            var uniqueIndexCheck = await _genericService.CheckRecordExist(_billableItemsUnitOfWork,
                bi => bi.Id != id && bi.Hcpcs == dto.Hcpcs && bi.Mod1 == dto.Mod1 && bi.Mod2 == dto.Mod2 &&
                bi.Mod3 == dto.Mod3 && bi.Mod4 == dto.Mod4 && bi.EntityId == billableItemEntityId &&
                bi.AttributeType == dto.AttributeType && bi.AttributeTypeValue == dto.AttributeTypeValue, null, false);
            if (uniqueIndexCheck is null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.DuplicateBillableItemRecord);

            // If CPT Code is provided, verify its existence
            if (dto.CptCodeId != Guid.Empty)
            {
                var cptResult = await _genericService.CheckRecordExist(_cptCodesUnitOfWork, e => e.Id == dto.CptCodeId, null, false);
                if (cptResult is not null)
                    return cptResult;
            }

            // Enforce charge limit based on entity fees/capacity
            var chargeLimitValidation = await ValidateChargeLimitAsync(entityIdFromToken, dto.ChargeAmount, dto.DefaultUnits, dto.Classification);
            if (chargeLimitValidation is not null)
                return chargeLimitValidation;

            // Read the existing billable item by ID
            var billable = await _billableItemsUnitOfWork.ReadByIdAsync(id);

            // Nullify CPT code if it's empty
            if (dto.CptCodeId == Guid.Empty) dto.CptCodeId = null;

            // Save the current short description before updating
            var billableShortDescBeforeUpdate = billable.ShortDescription;

            // Map the updated values from DTO into the existing entity
            billable = dto.Adapt(billable);
            billable.Id = id;

            // Update the billable item in DB
            await _billableItemsUnitOfWork.UpdateAsync(billable);

            if (billable is not null)
            {
                var currentBillableItemHistory = await _billableItemsHistoryUnitOfWork.ReadRecordByExpressionAsync(bh => bh.BillableItemId == id && bh.IsCurrent == true);
                if (currentBillableItemHistory != null)
                {
                    currentBillableItemHistory.IsCurrent = false;
                    await _billableItemsHistoryUnitOfWork.UpdateAsync(currentBillableItemHistory);
                }
                var history = billable.Adapt<BillableItemsHistory>();
                history.Id = Guid.NewGuid();
                history.BillableItemId = billable.Id;
                history.IsCurrent = true;
                await _billableItemsHistoryUnitOfWork.CreateAsync(history);
            }

            // Check if the item has orders and if the short description has changed
            var billableItemOrdersExist = await _orderBillableItemsUnitOfWork.IsRecordExistByExpressionAsync(ob => ob.BillableItemHistoryId == id && ob.Order.PaymentProcessing != null);
            if (billableShortDescBeforeUpdate == dto.ShortDescription || !billableItemOrdersExist)
                return await _genericService.CreateResponse(ResponseMessages.Success,
                    ResponseMessages.Updated(ResponseMessages.BillableItems));

            // Update product in Stripe if necessary
            var ct = new CancellationToken();
            await _productAdp.EditProductAdapter<StripeProductData>(new UpdateStripeProduct { Id = id.ToString(), Active = true, Name = dto.ShortDescription }, ct);

            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Updated(ResponseMessages.BillableItems));
        }

        private static string FormatPhoneNumber(string phoneNumber)
        {
            var digits = new string(phoneNumber.Where(char.IsDigit).ToArray());

            return digits.Length == 10 ? $"({digits[..3]}) {digits.Substring(3, 3)}-{digits[6..]}" : phoneNumber;
        }
    }
}