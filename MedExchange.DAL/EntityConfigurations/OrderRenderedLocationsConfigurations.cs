namespace MedExchange.DAL.EntityConfigurations;
public class OrderRenderedLocationsConfigurations: BaseEntityConfiguration<OrderRenderedLocations>
{
    public override void Configure(EntityTypeBuilder<OrderRenderedLocations> builder)
    {
        base.Configure(builder);
        builder.HasKey(or => new { or.LocationId, or.OrderId });

        builder.HasOne(or => or.Order)
               .WithMany(o => o.OrderRenderedLocations)
               .HasForeignKey(or => or.OrderId);

        builder.HasOne(or => or.Location)
               .WithMany(b => b.OrderRenderedLocations)
               .HasForeignKey(or => or.LocationId);

        builder.Ignore(or => or.Name);
    }
}
