namespace MedExchange.DAL.EntityConfigurations
{
    public class RegisterationCodeConfiguration : BaseEntityConfiguration<RegisterationCode>
    {
        public override void Configure(EntityTypeBuilder<RegisterationCode> builder)
        {
            base.Configure(builder);
            builder.Ignore(x => x.Name);
            builder.HasIndex(x => x.Code).IsUnique();
            builder.Property(x => x.Code).IsRequired();
            builder.Property(x => x.IsUsed).HasDefaultValue(null);
            builder.Property(x => x.UsedAt).HasDefaultValue(null);
            builder.Property(x => x.UserId).HasDefaultValue(null);
            builder.HasOne(x => x.User).WithOne(x => x.RegisterationCode);
        }
    }
}