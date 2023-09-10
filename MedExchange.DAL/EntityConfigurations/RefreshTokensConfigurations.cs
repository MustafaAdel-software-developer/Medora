namespace MedExchange.DAL.EntityConfigurations
{
    public class RefreshTokensConfigurations : BaseEntityConfiguration<RefreshToken>
    {
        public override void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            base.Configure(builder);
            builder.HasKey(r => r.Id);
            builder.Ignore(r => r.Name);
            builder.Ignore(r => r.DeletedAt);
            builder.Ignore(r => r.IsDeleted);
            builder.Ignore(r => r.UpdatedAt);
        }
    }
}