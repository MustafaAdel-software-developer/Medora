namespace MedExchange.Common.Contracts.Services.EncryptionService
{
    public interface IEncryptionService
    {
        X509Certificate2 GenerateSelfSignedCertificate(string entityId);
        X509Certificate2 ReadCertificate(string entityId);
        string Encrypt(RSA publicKey, string data);
        string Decrypt(RSA privateKey, string encryptedData);
    }
}
