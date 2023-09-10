namespace MedExchange.DAL.EntityConfigurations
{
    public class MedicalLicensesConfigurations : BaseEntityConfiguration<MedicalLicenses>
    {
        public override void Configure(EntityTypeBuilder<MedicalLicenses> builder)
        {
            base.Configure(builder);
            builder.Ignore(p => p.Name);
            builder.HasIndex(ml => ml.LicenseNumber).IsUnique();
        }
    }
}