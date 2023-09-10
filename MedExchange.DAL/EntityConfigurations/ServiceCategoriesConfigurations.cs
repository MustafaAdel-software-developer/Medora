namespace MedExchange.DAL.EntityConfigurations
{
    public class ServiceCategoriesConfigurations : BaseEntityConfiguration<ServiceCategories>
    {
        public override void Configure(EntityTypeBuilder<ServiceCategories> builder)
        {
            base.Configure(builder);
            builder.HasOne(sb => sb.Services)
                .WithMany(s => s.serviceCategories)
                .HasForeignKey(sb => sb.ServiceId);

            builder.HasOne(sb => sb.Categories)
                .WithMany(c => c.ServiceCategories)
                .HasForeignKey(sb => sb.CategoryId);

            builder.Ignore(sb => sb.Name);
            builder.Property(sb => sb.IsEnabled).HasDefaultValue(true);
        }
    }
}