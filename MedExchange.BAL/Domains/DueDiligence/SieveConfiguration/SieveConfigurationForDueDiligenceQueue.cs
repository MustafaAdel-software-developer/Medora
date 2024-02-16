namespace MedExchange.BAL.Domains.DueDiligence.SieveConfiguration
{
    public class SieveConfigurationForDueDiligenceQueue : ISieveConfiguration
    {
        public void Configure(SievePropertyMapper mapper)
        {
            mapper.Property<DueDiligenceInfoForAllReadDto>(e => e.Status)
                  .CanFilter();
            mapper.Property<DueDiligenceInfoForAllReadDto>(e => e.EntityType)
                  .CanFilter();
            mapper.Property<DueDiligenceInfoForAllReadDto>(e => e.IsReDueDiligence)
                  .CanFilter();
            mapper.Property<DueDiligenceInfoForAllReadDto>(e => e.Identification.Entity.Name)
                  .CanFilter();
            mapper.Property<DueDiligenceInfoForAllReadDto>(e => e.Identification.ApplicationUser.FirstName)
                  .CanFilter();
            mapper.Property<DueDiligenceInfoForAllReadDto>(e => e.Identification.ApplicationUser.LastName)
                  .CanFilter();

            mapper.Property<DueDiligenceVerificationQueues>(e => e.Status)
                  .CanFilter();
            mapper.Property<DueDiligenceVerificationQueues>(e => e.EntityType)
                  .CanFilter();
            mapper.Property<DueDiligenceVerificationQueues>(e => e.IsReDueDiligence)
                  .CanFilter();
            mapper.Property<DueDiligenceVerificationQueues>(e => e.Identification.Entity.Name)
                  .CanFilter();
            mapper.Property<DueDiligenceVerificationQueues>(e => e.Identification.ApplicationUser.FirstName)
                  .CanFilter();
            mapper.Property<DueDiligenceVerificationQueues>(e => e.Identification.ApplicationUser.LastName)
                  .CanFilter();
        }
    }
}