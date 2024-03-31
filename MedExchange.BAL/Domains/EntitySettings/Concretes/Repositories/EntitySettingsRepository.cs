namespace MedExchange.BAL.Domains.EntitySettings.Concretes.Repositories
{
    public class EntitySettingsRepository : BaseRepository<Common.Entities.EntitySettings>, IEntitySettingsRepository
    {
        public EntitySettingsRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<GlobalPracticeLimitForReadDto> GetGlobalPracticeLimit(Guid entityId)
        {
            var entitySettings = await _table.AsSplitQuery().Where(es => es.EntityId == entityId).ToListAsync();
            var settingsDict = entitySettings.ToDictionary(es => es.Key, es => es.Value);

            return new GlobalPracticeLimitForReadDto
            {
                HasMinimumAge = ToBoolean(settingsDict.GetValueOrDefault("HasMinimumAge")),
                MinimumAge = ToInt(settingsDict.GetValueOrDefault("MinimumAge")),
                MinimumAgeAlertMessage = settingsDict.GetValueOrDefault("MinimumAgeAlertMessage"),
                HasMaximumAge = ToBoolean(settingsDict.GetValueOrDefault("HasMaximumAge")),
                MaximumAge = ToInt(settingsDict.GetValueOrDefault("MaximumAge")),
                MaximumAgeAlertMessage = settingsDict.GetValueOrDefault("MaximumAgeAlertMessage"),
                IsDisallowedUnspecifiedGender = ToBoolean(settingsDict.GetValueOrDefault("IsDisallowedUnspecifiedGender")),
                ProhibitOrderingProviderSelfOrders = ToBoolean(settingsDict.GetValueOrDefault("ProhibitOrderingProviderSelfOrders"))
            };
        }

        public async Task<GeneralSettingsForReadDto> GetGeneralSettings(Guid entityId)
        {
            var generalSettings = await _table.AsSplitQuery().Where(es => es.EntityId == entityId).ToListAsync();
            var settingsDict = generalSettings.ToDictionary(es => es.Key, es => es.Value);

            return new GeneralSettingsForReadDto
            {
                IsIncludeOrderBarcodeOnCheckInPass = ToBoolean(settingsDict.GetValueOrDefault("IsIncludeOrderBarcodeOnCheckInPass")),
                DefaultTimeZone = settingsDict.GetValueOrDefault("DefaultTimeZone")
            };
        }

        public async Task<T> ChangeEntitySettings<T>(T dto, Guid entityId) where T : EntitySettingsForCreateOrUpdateDto
        {
            var entitySettings = await _table.AsSplitQuery()
                .Where(es => es.EntityId == entityId)
                .ToListAsync();

            var entitySettingsDict = entitySettings.ToDictionary(es => es.Key);

            var newEntitySettings = new List<Common.Entities.EntitySettings>();

            foreach (var entitySettingDto in dto.GetType().GetProperties().Where(p => p.DeclaringType == typeof(T)))
            {
                if (entitySettingsDict.TryGetValue(entitySettingDto.Name, out var existingSetting))
                {
                    existingSetting.Value =
                        entitySettingDto.GetValue(dto, null)?.ToString();
                }
                else
                {
                    newEntitySettings.Add(new Common.Entities.EntitySettings
                    {
                        Key = entitySettingDto.Name,
                        Value = entitySettingDto.GetValue(dto, null)?.ToString(),
                        EntityId = entityId
                    });
                }
            }

            if (newEntitySettings.Any())
            {
                await _table.AddRangeAsync(newEntitySettings);
            }
            await DbContext.SaveChangesAsync();

            entitySettingsDict.Clear();

            return dto;
        }


        private static bool ToBoolean(string value)
        {
            return bool.TryParse(value, out var result) && result;
        }

        private static int? ToInt(string value)
        {
            return int.TryParse(value, out var result) ? result : (int?)null;
        }
    }
}