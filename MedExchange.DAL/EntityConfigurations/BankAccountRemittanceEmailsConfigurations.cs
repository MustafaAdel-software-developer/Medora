using MedExchange.Common.Entities;

namespace MedExchange.DAL.EntityConfigurations
{
    public class BankAccountRemittanceEmailsConfigurations : BaseEntityConfiguration<BankAccountRemittanceEmails>
    {
        public override void Configure(EntityTypeBuilder<BankAccountRemittanceEmails> builder)
        {
            base.Configure(builder);
            builder.Ignore(b => b.Name);
            builder.Property(b => b.IsEnabled).HasDefaultValue(true);
            builder.HasOne(e => e.BankAccountInfos)
              .WithMany(b => b.RemittanceEmails)
              .HasForeignKey(e => e.BankAccountInfoId)
              .HasPrincipalKey(b => b.Id);
        }
    }
}