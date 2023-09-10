namespace MedExchange.DAL.EntityConfigurations
{
    public class BankAccountInfosConfigurations : BaseEntityConfiguration<BankAccountInfos>
    {
        public override void Configure(EntityTypeBuilder<BankAccountInfos> builder)
        {
            base.Configure(builder);
            builder.Ignore(b => b.Name);
            builder.Property(b => b.IsEnabled).HasDefaultValue(true);
            builder.Property(b => b.IsDefault).HasDefaultValue(false);
        }
    }
}