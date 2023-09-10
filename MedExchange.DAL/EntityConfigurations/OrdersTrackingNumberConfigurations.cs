namespace MedExchange.DAL.EntityConfigurations
{
    public class OrdersTrackingNumberConfigurations : BaseEntityConfiguration<OrdersTrackingNumber>
    {
        public override void Configure(EntityTypeBuilder<OrdersTrackingNumber> builder)
        {
            base.Configure(builder);

            // Set the default value for CreatedAt to getutcdate()
            builder.Property(o => o.CreatedAt)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("getutcdate()");

            // Configure OrderTrackingNumberId as an identity column
            builder.Property(o => o.OrderTrackingNumberId)
                .ValueGeneratedOnAdd()  // Marks the column as an identity
                .HasColumnType("bigint") // Specify column type
                .UseIdentityColumn(100001, 1); // Set start value and increment
        }
    }
}
