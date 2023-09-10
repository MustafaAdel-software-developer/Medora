namespace MedExchange.DAL.EntityConfigurations
{
    public class PhoneNumbersConfirmationConfigurations : BaseEntityConfiguration<PhoneNumbersConfirmation>
    {
        public override void Configure(EntityTypeBuilder<PhoneNumbersConfirmation> builder)
        {
            base.Configure(builder);
            builder.Ignore(p => p.Name);
        }
    }
}
