namespace MedExchange.BAL.Domains.Identification.Contracts.Services
{
    public interface IIdentificationService
    {
        Task<OneOf<IdentificationFlowForReadDto, Response>> CreateEntityIdentificationFlow(IdentificationFlowForCreateDto dto);

        Task<Response> SetupIncompleteIdentificationDataForIndividual(IncompleteIdentificationForCreateDto createDto, Guid linkId);

        Task<OneOf<IncompleteIdentificationForReadDto, Response>> GetSelfieAndIdentityDataForIndividual(Guid identificationId);

        Task<OneOf<AssignDueDiligenceForReadDto, Response>> AssignDueDiligenceAsync(AssignDueDiligenceForCreateDto dto, bool isNew);

        Task<OneOf<DueDiligenceDataForReadDto, Response>> GetAssignedDueDiligenceDataByEntityId(Guid entityId);

        Task<Response> UpdateAssignedDueDiligenceByIdentifierId(Guid identifierId, DueDiligenceDataForUpdateDto dto);

        Task<Response> VerifyProvider(string userId, IndividualVerificationForCreateDto dto);

        Task<OneOf<IndividualVerificationForReadDto, Response>> GetVerifyProviderData(Guid id);

        Task<Response> EditIndividual(Guid identifierId, IndividualVerificationForUpdateDto dto);

        Task<OneOf<string, Response>> CreateIndividualPracticeForExistingProvider(string userId, TechnicalSupportCreateDto technicalSupportCreateDto);

        Task<Response> SendCompleteProviderIdentityLink(SendIdentityDocumentsLinkDto dto);

        Task<OneOf<string, Response>> GetIdentifierIdByCompleteIdentityLink(Guid linkId);
    }
}