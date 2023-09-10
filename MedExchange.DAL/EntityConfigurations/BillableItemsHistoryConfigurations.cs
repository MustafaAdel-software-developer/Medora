namespace MedExchange.DAL.EntityConfigurations
{
    public class BillableItemsHistoryConfugurations : BaseEntityConfiguration<BillableItemsHistory>
    {
        public override void Configure(EntityTypeBuilder<BillableItemsHistory> builder)
        {
            base.Configure(builder);

            builder.HasKey(b => b.Id);

            builder.HasOne(b => b.BillableItem)
              .WithMany()
              .HasForeignKey(b => b.BillableItemId)
              .OnDelete(DeleteBehavior.Restrict);

            builder.Property(b => b.IsCurrent)
              .IsRequired()
              .HasDefaultValue(true);

            builder.Property(b => b.Classification)
              .HasColumnType("int")
              .HasDefaultValue(Classification.ServiceBillableItem)
              .IsRequired();

            builder.HasIndex(b => b.IsCurrent);
        }
    }
}