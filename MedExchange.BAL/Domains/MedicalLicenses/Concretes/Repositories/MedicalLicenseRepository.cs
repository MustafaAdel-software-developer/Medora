public class MedicalLicenseRepository : BaseRepository<MedicalLicenses>, IMedicalLicenseRepository
{
    public MedicalLicenseRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<List<MedicalLicenses>> GetAllMedicalLicensesByIdentifierIdAsync(Guid identifierId)
    {
        return await _table.Where(a => a.IdentifierId == identifierId).ToListAsync();
    }
}