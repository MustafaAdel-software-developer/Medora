public interface IMedicalLicenseUnitOfWork : IBaseUnitOfWork<MedicalLicenses>
{
    Task<List<MedicalLicenseForReadDto>> GetAllMedicalLicensesByIdentifierId(Guid Id);
}