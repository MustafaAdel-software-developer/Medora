namespace MedExchange.DAL.EntityConfigurations
{
    public class PatientsConfigurations : BaseEntityConfiguration<Patients>
    {
        public override void Configure(EntityTypeBuilder<Patients> builder)
        {
            base.Configure(builder);
            builder.Ignore(a => a.Name);
            //order table relationship one to one
            builder.HasOne(a => a.Order)
                .WithOne(a => a.Patient)
                .HasForeignKey<Patients>(a => a.OrderId);

            builder.Property(a => a.MedicalRecordNumber)
                .HasColumnType("nvarchar(1000)")
                .HasMaxLength(1000);
        }
    }
}