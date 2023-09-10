namespace MedExchange.DAL.EntityConfigurations
{
    public class CategoriesConfigurations : BaseEntityConfiguration<Categories>
    {
        public override void Configure(EntityTypeBuilder<Categories> builder)
        {
            base.Configure(builder);

            builder.Property(e => e.Id).ValueGeneratedOnAdd().HasDefaultValueSql("NEWID()");
            builder.HasIndex(x => x.Key).IsUnique();
            builder.Property(s => s.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            builder.Property(e => e.IsEnabled).HasDefaultValue(true);
            builder.Property(e => e.IsDeleted).HasDefaultValue(false);
            builder.Property(e => e.IsSelectable).HasDefaultValue(true);
        }
    }
}