public class DueDiligenceRepository : BaseRepository<DueDiligenceVerificationQueues>, IDueDiligenceRepository
{
    private CancellationToken _cancellationToken = new CancellationToken();
    private readonly ISieveProcessor _sieveProcessor;
    private readonly UserManager<ApplicationUser> _userManager;

    public DueDiligenceRepository(ApplicationDbContext dbContext, ISieveProcessor sieveProcessor, UserManager<ApplicationUser> userManager) : base(dbContext)
    {
        _sieveProcessor = sieveProcessor;
        _userManager = userManager;
    }

    public async Task<(List<DueDiligenceInfoForAllReadDto>, int)> GetAllDueDiligenceQueue(SieveModel sieveModel)
    {
        var query = _table
          .AsNoTracking()
          .Where(q => q.Identification.Entity.DeletedAt == null)
          .Select(q => new DueDiligenceInfoForAllReadDto
          {
              Id = q.Id,
              Status = q.Status,
              UserName = new NamingFormatter()
              {
                  FirstName = q.Identification.ApplicationUser.FirstName,
                  LastName = q.Identification.ApplicationUser.LastName,
                  NamingFormatterType = "FL"
              }.ToString(),

              ApprovedBy = q.ApprovedBy,
              DeniedBy = q.DeniedBy,
              CreatedAt = DateTime.SpecifyKind(q.CreatedAt, DateTimeKind.Utc),
              Entity = q.Identification.Entity.Adapt<EntityForReadDto>(),
              Identifications = q.Identification.Adapt<IdentificationForReadDto>(),
              EntityType = q.EntityType,
              IsReDueDiligence = q.IsReDueDiligence,
              Identification = q.Identification
          });

        var filtredModel = new SieveModel();
        filtredModel.Filters = sieveModel.Filters;

        query = query.AsSplitQuery();

        var totalQuery = _sieveProcessor.Apply(filtredModel, query);
        var totalCount = totalQuery.Count();

        query = _sieveProcessor.Apply(sieveModel, query);
        return (query.ToList(), totalCount);
    }

    public async Task<DateTime?> GetDueDiligenceApprovalDateByIdentitificationId(Guid id)
    {
        var approvalDate = await _table.Where(q => q.IdentificationId == id)
            .Select(q => q.ApprovedAt)
            .FirstOrDefaultAsync();
        return approvalDate;
    }

    public async Task<DueDiligenceInfoForOneReadDto> GetDueDiligenceById(Guid id)
    {
        var query =
             _table
            .Where(q => q.Id == id)
            .Select(q => new
            {
                q.Id,
                q.Status,
                UserName = new NamingFormatter()
                {
                    FirstName = q.Identification.ApplicationUser.FirstName,
                    LastName = q.Identification.ApplicationUser.LastName,
                    NamingFormatterType = "FL"
                }.ToString(),
                q.Identification.Entity,
                q.EntityType,
                q.Identification,
                q.Identification.Npis,
                q.Identification.AssignTaxonomies,
                q.Identification.MedicalLicenses,
                q.Identification.ApplicationUser.PhoneNumber,
                q.Identification.ApplicationUser.Email,
                q.CreatedAt
            })
            .AsNoTracking();

        var result = await query
            .AsSplitQuery()
            .FirstOrDefaultAsync(_cancellationToken);

        if (result != null)
        {
            var dueDiligenceInfo = new DueDiligenceInfoForOneReadDto
            {
                Id = result.Id,
                EntityType = result.EntityType,
                Status = result.Status,
                UserName = result.UserName,
                RegisteredPhoneNumber = result.PhoneNumber,
                RegisteredEmail = result.Email,
                CreatedAt = DateTime.SpecifyKind(result.CreatedAt, DateTimeKind.Utc),
                Entity = result.Entity.Adapt<EntityForDetailedReadDto>(),
                Identification = result.Identification.Adapt<IdentificationForReadDto>(),
                NPIs = result.Npis.Adapt<List<NPIsForReadDto>>(),
                AssignTaxonomies = result.AssignTaxonomies.Adapt<List<AssignTaxonomiesForReadDto>>(),
                MedicalLicenses = result.MedicalLicenses.Adapt<List<MedicalLicenseForReadDto>>(),
            };

            return dueDiligenceInfo;
        }

        return null;
    }
}