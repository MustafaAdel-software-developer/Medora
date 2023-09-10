namespace MedExchange.DAL.EntityConfigurations
{
    public class EntitySavedServicesConfigurations : BaseEntityConfiguration<EntitySavedServices>
    {
        public override void Configure(EntityTypeBuilder<EntitySavedServices> builder)
        {
            base.Configure(builder);
            builder.HasIndex(e => new { e.EntityId, e.ServiceId }).IsUnique();
            builder.Ignore(e => e.Name);
        }
    }
}