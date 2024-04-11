namespace MedExchange.BAL.Domains.EntityUserPreferences.Concretes.Repositories
{
    public class EntityUserPreferencesRepository : BaseRepository<Common.Entities.EntityUserPreferences>, IEntityUserPreferencesRepository
    {
        public EntityUserPreferencesRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<UserPreferencesForReadDto> GetUserPreferences(Guid entityUserId)
        {
            var prefs = await _table
                .Where(up => up.EntityUserId == entityUserId)
                .ToListAsync();

            var prefsDict = prefs.ToDictionary(up => up.Key, up => up.Value);

            return new UserPreferencesForReadDto
            {
                LastDashboardView = ToEnum(prefsDict.GetValueOrDefault(nameof(UserPreferencesForReadDto.LastDashboardView)), DashboardView.Rendering),
                IsDefaultPractice = ToBoolean(prefsDict.GetValueOrDefault(nameof(UserPreferencesForReadDto.IsDefaultPractice))),
                IsBannerRead = ToBoolean(prefsDict.GetValueOrDefault(nameof(UserPreferencesForReadDto.IsBannerRead))),
                IsCheckListClosed = ToBoolean(prefsDict.GetValueOrDefault(nameof(UserPreferencesForReadDto.IsCheckListClosed)))
            };
        }

        public async Task<bool> CheckUserPreferenceValue(UserPreferenceForCreateOrUpdateDto dto) {
            return await _table.AnyAsync(p => 
            p.EntityUserId == dto.EntityUserId &&
            p.Key == dto.Key &&
            p.Value == dto.Value);
        }
        public async Task<UserPreferenceForCreateOrUpdateDto> ChangeUserPreferences(UserPreferenceForCreateOrUpdateDto dto)
        {

            var existingPref = await _table
                .FirstOrDefaultAsync(p =>
                    p.EntityUserId == dto.EntityUserId &&
                    p.Key == dto.Key);

            if (existingPref != null)
            {
                existingPref.Value = dto.Value;
                existingPref.UpdatedAt = DateTime.UtcNow;
            }
            else
            {
                var newPref = new Common.Entities.EntityUserPreferences
                {
                    Key = dto.Key,
                    Value = dto.Value,
                    EntityUserId = dto.EntityUserId,
                    CreatedAt = DateTime.UtcNow
                };
                await _table.AddAsync(newPref);
            }

            await DbContext.SaveChangesAsync();
            return dto;
        }

        private static bool ToBoolean(string? value)
        {
            if (string.IsNullOrEmpty(value))
                return false;
            return value == "1" || value.ToLower() == "true" ;
        }

        private static TEnum ToEnum<TEnum>(string? value, TEnum defaultValue) where TEnum : struct
        {
            return Enum.TryParse<TEnum>(value, out var result) ? result : defaultValue;
        }

    }
}
