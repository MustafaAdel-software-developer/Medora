namespace MedExchange.DAL.EntityConfigurations
{
    public class NotificationsConfigurations : BaseEntityConfiguration<Notifications>
    {
        public override void Configure(EntityTypeBuilder<Notifications> builder)
        {
            base.Configure(builder);
            builder
                .HasKey(x => x.Id);
            builder.Property(p => p.Id)
                .ValueGeneratedOnAdd();

            builder
               .Ignore(x => x.Name);
            builder
               .Property(sl => sl.IsEnabled)
               .HasDefaultValue(true);

            builder
               .Property(sl => sl.IsDeleted)
               .HasDefaultValue(false);

            builder.Property(s => s.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");
        }
    }
}