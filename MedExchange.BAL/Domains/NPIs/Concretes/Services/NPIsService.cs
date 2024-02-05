namespace MedExchange.BAL.Domains.NPI.Concretes.Services
{
    public class NPIsService : INPIsService
    {
        private readonly IGenericService _genericService;
        private readonly INPIsUnitOfWork _npisUnitOfWork;
        private readonly IValidator<NPIsForCreateDto> _NPIsForCreateDtoValidator;
        private readonly IIdentificationUnitOfWork _identificationUnitOfWork;

        public NPIsService(IGenericService genericService, INPIsUnitOfWork npisUnitOfWork, IValidator<NPIsForCreateDto> nPIsForCreateDtoValidator, IIdentificationUnitOfWork identificationUnitOfWork)
        {
            _genericService = genericService;
            _npisUnitOfWork = npisUnitOfWork;
            _NPIsForCreateDtoValidator = nPIsForCreateDtoValidator;
            _identificationUnitOfWork = identificationUnitOfWork;
        }

        public async Task<OneOf<List<NPIsForReadDto>, ValidationResponse, Response>> AssignNPIsToIdentifierId(Guid identifierId, List<NPIsForCreateDto> listOfNPIs)
        {
            var checkIdentifierIdRecord = await _genericService.GetRecordExist(_identificationUnitOfWork, i => i.Id == identifierId);
            if (checkIdentifierIdRecord.IsT1)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.IdentifierIdNotFound);

            var createdNpisList = new List<NPIs>();

            foreach (var npi in listOfNPIs)
            {
                ValidationResult validationResult = await _NPIsForCreateDtoValidator.ValidateAsync(npi);
                if (!validationResult.IsValid) return new ValidationResponse { Errors = validationResult.Errors };

                var checkIdentifierIdAndNPINumberRecord = await _genericService.GetRecordExist(_npisUnitOfWork, i => i.IdentifierId == identifierId && i.NpiNumber == npi.NpiNumber);
                if (checkIdentifierIdAndNPINumberRecord.IsT0)
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.ThisNpiAlreadyAssignedToThisIdentifierId);

                var mappedNpi = npi.Adapt<NPIs>();
                mappedNpi.IdentifierId = identifierId;
                var createdNpi = await _npisUnitOfWork.CreateAsync(mappedNpi);
                createdNpisList.Add(createdNpi);
            }
            var createdNpis = createdNpisList.Adapt<List<NPIsForReadDto>>();
            return createdNpis;
        }

        public async Task<OneOf<List<NPIsForReadDto>, Response>> GetNPIsByIdentifierId(Guid id)
        {
            var identifierExist = await _identificationUnitOfWork.IsRecordExistByExpressionAsync(a => a.Id == id);
            if (identifierExist == false)
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.IdentifierIdNotFound);
            }
            return await _npisUnitOfWork.GetAllNPIsByIdentifierId(id);
        }
    }
}