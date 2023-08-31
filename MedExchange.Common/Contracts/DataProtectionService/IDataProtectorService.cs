namespace MedExchange.Common.Contracts.DataProtectionService
{
    public interface IDataProtectorService
    {
        string ProtectData(string data);

        string UnprotectData(string protectedData);
    }
}