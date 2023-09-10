namespace MedExchange.DAL.EntityConfigurations
{
    public class TeamsConfigurations : BaseEntityConfiguration<Teams>
    {
        public override void Configure(EntityTypeBuilder<Teams> builder)
        {
            base.Configure(builder);

            builder.HasOne(t => t.Entity)            
                .WithMany(e => e.Teams)          
                .HasForeignKey(t => t.EntityId);
        }
    }
}
