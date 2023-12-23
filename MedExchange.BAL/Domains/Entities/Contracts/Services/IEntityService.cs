namespace MedExchange.BAL.Domains.Entities.Contracts.Services
{
    public interface IEntityService
    {
        Task<Response> ResendStaffInvitation(Guid invitationId, bool isAdmin);

        Task<Response> InviteStaff(InvitationDataDto invitations, Guid entityId);

        Task<List<EntityForReadDto>> GetAllEntitiesAsync(SieveModel sieveModel);

        Task<OneOf<EntityForDetailedReadDto, Response>> GetEntityByIdAsync(Guid id);

        Task<OneOf<TechnicalSupportReadDto, Response>> GetTechnicalSupportInfoByEntityIdAsync(Guid id);

        Task<OneOf<List<EntitiesToBeJoinedReadDto>, Response>> GetAllEntitiesToBeJoined(string userId);

        Task<OneOf<Response, string, AuthResponse>> UpdateInvitationStatus(InvitationUpdateRequest invitationUpdate);

        Task<OneOf<DashboardCardsReadDto, Response>> GetEntityDashboardCards(Guid entityId, int days);

        Task<OneOf<List<BestSellingServicesReadDto>, Response>> GetBestSellingServices(Guid entityId, int days);

        Task<OneOf<List<TopOrderingProvidersReadDto>, Response>> GetTopOrderingProviders(Guid entityId, int days);

        Task<OneOf<EntityFavouritePracticeForReadDto, Response>> AddFavouritePractice(EntityFavouritePracticeForCreateDto dto);

        Task<Response> RemoveFavouritePractice(Guid entityId, Guid favouritePracticeId);

        Task<OneOf<List<EntityFavouritePracticesForReadDto>, Response>> EntityFavouritePractices(Guid entityId);

        Task<OneOf<EntityProvidersToOrderReadDto, Response>> GetEntityUsersProviders(Guid entityId);

        Task<OneOf<PracticeProfileForReadDto, Response>> GetPracticeProfile(Guid practiceId);

        Task<string> GetEntityName(Guid entityId);

        Task<string> GetDBAName(Guid entityId);

        Task<DateTime> GetCreatedAt(Guid entityId);

        Task<OneOf<AllPracticesForReadDto, Response>> GetAllPracticesExceptLoggedInPractice(Guid entityId, SieveModel sieveModel, string searchState);

        Task<List<EntityResultedOrdersDto>> GetEntitiesRemitsWorkList();

        Task<OneOf<List<ResultedOrdersDto>, Response>> EntityResultedOrders(Guid entityId);

        Task<bool> IsEntityApproved(Guid entityId);

        Task<OneOf<List<EntityServicesForReadDto>, Response>> GetEntityServices(Guid entityId, SieveModel sieveModel);

        Task<OneOf<EntityOrdersSettingsDto, Response>> SetOrdersSettings(Guid entityId, EntityOrdersSettingsDto dto);

        Task<Response> ChangeEntitySettings<T>(T dto, Guid entityId) where T : EntitySettingsForCreateOrUpdateDto;

        Task<OneOf<GlobalPracticeLimitForReadDto, Response>> GetGlobalPracticeLimit(Guid entityId);

        Task<OneOf<GeneralSettingsForReadDto, Response>> GetGeneralSettings(Guid entityId);

        Task<OneOf<ImpersonatePracticeUserReadDto, AuthResponse, Response>> ImpersonatePracticeUser(Guid practiceId, ImpersonatePracticeUserDto dto);

        Task<Response> UpdatePracticeForAdmin(AllPracticesForAdminUpdateAllDto dtos);

        Task<Response> UpdateFessAndMaxChargePracticeForAdmin(EditFessAndMaxChargeForAllPracticesAllDto dtos);

        Task<List<AllPracticesForAdminReadDto>> GetAllPracticesForAdmin(SieveModel sieveModel);

        Task<OneOf<AuthResponse, Response>> EndEntityImpersonation(ExistImpersonateUserInPracticeDto dto);

        Task<List<Practices>> GetAllPracticesName();

        Task<List<Practices>> GetAllPracticesNameExceptEntityId(Guid entityId);

        Task<OneOf<AuthResponse, Response>> EnableOrDisableRenderView(Guid entityId, bool isRenderingEnabled);

        Task<OneOf<PracticeCheckListDto, Response>> GetPracticeCheckList(Guid practiceId);

        Task<OneOf<Response, TechnicalSupportReadDto>> GetEntityTechnicalDataFromServiceIdTask(Guid serviceId);

        Task<OneOf<List<PracticeUsersToImpersonateForReadDto>, Response>> GetPracticeUsersToImpersonate(Guid practiceId);
    }
}