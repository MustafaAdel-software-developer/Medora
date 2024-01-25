public interface IMedicalLicenseRepository : IBaseRepository<MedicalLicenses>
{
    Task<List<MedicalLicenses>> GetAllMedicalLicensesByIdentifierIdAsync(Guid identifierId);
}