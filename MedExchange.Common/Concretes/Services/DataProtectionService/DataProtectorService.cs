using MedExchange.Common.Contracts.DataProtectionService;

namespace MedExchange.Common.Concretes.Services.DataProtectionService
{
    public class DataProtectorService : IDataProtectorService
    {
        private readonly IDataProtector _dataProtector;

        public DataProtectorService(IDataProtectionProvider dataProtectionProvider)
        {
            _dataProtector = dataProtectionProvider.CreateProtector("MedExchange.Common.EmailService");
        }

        public string ProtectData(string data)
        {
            return _dataProtector.Protect(data);
        }

        public string UnprotectData(string protectedData)
        {
            return _dataProtector.Unprotect(protectedData);
        }
    }
}