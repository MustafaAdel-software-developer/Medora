namespace MedExchange.DAL.EntityConfigurations
{
    public class UserJourneyConfiguration : BaseEntityConfiguration<UserJourney>
    {
        public override void Configure(EntityTypeBuilder<UserJourney> builder)
        {
            base.Configure(builder);

            builder.HasKey(x => x.Id);
            builder.Property(s => s.Id).HasDefaultValueSql("NEWID()");
            builder.Property(s => s.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            builder.Ignore(s => s.Name);
            builder.Ignore(s => s.IsDeleted);
            builder.Ignore(s => s.IsEnabled);
            builder.Ignore(s => s.UpdatedAt);
            builder.Ignore(s => s.DeletedAt);
            builder.Property(uj => uj.EntityId).IsRequired(false);

        }
    }
}
