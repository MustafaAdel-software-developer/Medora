namespace MedExchange.Common.Concretes.Services.EncryptionService
{
    public class EncryptionService : IEncryptionService
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        public EncryptionService(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        public string Decrypt(RSA privateKey, string encryptedData)
        {
            var encryptedByteArray = Convert.FromBase64String(encryptedData);
            byte[] decryptedData = privateKey.Decrypt(encryptedByteArray, RSAEncryptionPadding.Pkcs1);
            return Encoding.UTF8.GetString(decryptedData);
        }

        public string Encrypt(RSA publicKey, string data)
        {
            byte[] encryptedData = publicKey.Encrypt(Encoding.UTF8.GetBytes(data), RSAEncryptionPadding.Pkcs1);
            return Convert.ToBase64String(encryptedData);
        }

        public X509Certificate2 GenerateSelfSignedCertificate(string entityId)
        {
            using (RSA rsa = RSA.Create(4096))
            {
                var request = new CertificateRequest($"cn={entityId}", rsa, HashAlgorithmName.SHA256,
                  RSASignaturePadding.Pkcs1);

                // Set certificate properties
                request.CertificateExtensions.Add(
                  new X509BasicConstraintsExtension(true, false, 0, true));

                // Create self-signed certificate
                var certificate = request.CreateSelfSigned(DateTimeOffset.Now, DateTimeOffset.MaxValue);
                string pathToSave = Path.Combine(Directory.GetCurrentDirectory(), Constants.Certificates);
                var certificateFileName = $"{entityId}.pfx";
                var certificatePath = Path.Combine(pathToSave, certificateFileName);
                var certBytes = certificate.Export(X509ContentType.Pfx);
                File.WriteAllBytes(certificatePath, certBytes);
                return certificate;
            }

        }

        private string GetCertificatePath(string entityId)
        {
            return Path.Combine(Directory.GetCurrentDirectory(), Constants.Certificates, $"{entityId}.pfx");
        }


        public  X509Certificate2 ReadCertificate(string entityId)
        {
            var certificatePath = GetCertificatePath(entityId);
                var cert = new X509Certificate2
                    (certificatePath, "",X509KeyStorageFlags.Exportable| X509KeyStorageFlags.PersistKeySet | X509KeyStorageFlags.MachineKeySet);
                return cert;
        }
    }
}
