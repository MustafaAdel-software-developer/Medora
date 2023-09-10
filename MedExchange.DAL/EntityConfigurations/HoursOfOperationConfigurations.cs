namespace MedExchange.DAL.EntityConfigurations
{
    public class HoursOfOperationConfigurations : BaseEntityConfiguration<HoursOfOperation>
    {
        public override void Configure(EntityTypeBuilder<HoursOfOperation> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.LocationId)
                   .IsRequired();

            builder.Property(x => x.DayOfWork)
                   .IsRequired();

            builder.Property(x => x.TimeType)
                   .IsRequired();

            builder.Property(x => x.StartTime)
                   .HasColumnType("time")
                   .IsRequired();

            builder.Property(x => x.EndTime)
                   .HasColumnType("time")
                   .IsRequired();

            builder.Property(x => x.CreatedAt)
                   .HasColumnType("datetime2")
                   .HasDefaultValueSql("getutcdate()");

            builder.HasQueryFilter(x => !x.IsDeleted);

            // Navigation properties can be configured if needed
            builder.HasOne(x => x.Location)
                   .WithMany(l => l.HoursOfOperations)
                   .HasForeignKey(x => x.LocationId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
