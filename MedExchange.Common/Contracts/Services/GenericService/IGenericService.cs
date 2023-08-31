namespace MedExchange.Common.Contracts.Services.GenericService
{
    public interface IGenericService
    {
        Task<ValidationResponse> ValidateDto<TDto>(TDto dto) where TDto : BaseDto;

        Task<Response> CheckUserExistsByEmail(string email, bool isAdmin);

        Task<Response> CheckPhoneNumberStatusAsync(string smsPhoneNumber, SmsReceiver smsReceiver);

        string FormatPhoneNumberToE164(string phoneNumber);

        Task<Response> CheckUserExistsByPhoneNumber(string phoneNumber);

        Task<Response> CheckUserExistsById(string id);

        Task<OneOf<ApplicationUser, Response>> GetUserById(string id, bool isExist);

        Task<OneOf<string, Response>> GetUserNameById(string id);

        Task<OneOf<ApplicationUser, Response>> GetUserByEmail(string email, bool isAdmin, bool isExist);

        Task<Response> CreateResponse(string status, string message);

        Task<Response> CheckRecordExist<TEntity>(IBaseUnitOfWork<TEntity> unitOfWork,
            Expression<Func<TEntity, bool>> expression, string intended, bool isExist)
            where TEntity : BaseEntity;

        Task<OneOf<TEntity, Response>> GetRecordExist<TEntity>(IBaseUnitOfWork<TEntity> unitOfWork,
            Expression<Func<TEntity, bool>> expression)
            where TEntity : BaseEntity;

        Task<OneOf<TEntity, Response>> GetRecordExistTracked<TEntity>(IBaseUnitOfWork<TEntity> unitOfWork,
            Expression<Func<TEntity, bool>> expression)
            where TEntity : BaseEntity;

        Task<OneOf<List<TEntity>, Response>> RetrieveRecordsByExpressionAsync<TEntity>(
            IBaseUnitOfWork<TEntity> unitOfWork, Expression<Func<TEntity, bool>> expression, bool checkAssignedRecords,
            string? intended)
            where TEntity : BaseEntity;

        string GenerateVerificationCode(int length);

        Task<Response> CheckImagesExtensions(IFormFile fileData);

        Task<string> HashMd5Value(string value);

        Task<bool> CompareInitialValueWithTableHashedValue(string initialValue);

        string GetExpiredLinkPage();

        Task<OneOf<AuthResponse, Response>> ExecuteLogOutTask(RefreshTokenDto refreshTokenDto);

        bool CheckEnvironment();

        int GetCaptureViaMobileSessionExpiration();

        Task<(string TechnicalSupportPhone, string SupportEmail)> GetTechnicalInfoForEmails();

        Task<string> HasTeamsWithProvidersAsync(string userId, Guid entityId);

        Task<(List<string> ProviderIds, bool HasTeamsWithoutProviders)> GetEntityUserTeamsProvidersIds();

        Task<List<T>> GetDtoAsATreeTask<T>(List<T> dto) where T : TreeableDto<T>, new();

        Task<GlobalInfo> GetGlobalInfo();
    }
}