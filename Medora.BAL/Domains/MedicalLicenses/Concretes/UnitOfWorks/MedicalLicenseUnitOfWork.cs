public class MedicalLicenseUnitOfWork : BaseUnitOfWork<MedicalLicenses>, IMedicalLicenseUnitOfWork
{
    private readonly IMedicalLicenseRepository _repository;

    public MedicalLicenseUnitOfWork(IBaseRepository<MedicalLicenses> repsitory, IMedicalLicenseRepository repository) : base(repsitory)
    {
        _repository = repository;
    }

    public async Task<List<MedicalLicenseForReadDto>> GetAllMedicalLicensesByIdentifierId(Guid Id)
    {
        var medicalLicenses = await _repository.GetAllMedicalLicensesByIdentifierIdAsync(Id);
        var mappedmedicalLicenses = medicalLicenses.Adapt<List<MedicalLicenseForReadDto>>();
        return mappedmedicalLicenses;
    }
}