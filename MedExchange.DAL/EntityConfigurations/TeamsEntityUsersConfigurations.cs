namespace MedExchange.DAL.EntityConfigurations
{
    internal class TeamsEntityUsersConfigurations : BaseEntityConfiguration<TeamsEntityUsers>
    {
        public override void Configure(EntityTypeBuilder<TeamsEntityUsers> builder)
        {
            base.Configure(builder);
            builder.Ignore(teu => teu.Name);

            builder.HasOne(teu => teu.Teams)
            .WithMany(t => t.TeamsEntityUsers)
            .HasForeignKey(teu => teu.TeamId);
            
            builder.HasOne(teu => teu.EntityUsers)
            .WithMany(t => t.TeamsEntityUsers)
            .HasForeignKey(teu => teu.EntityUserId);
        }
    }
}
