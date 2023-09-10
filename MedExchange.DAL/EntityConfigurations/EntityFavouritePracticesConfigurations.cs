namespace MedExchange.DAL.EntityConfigurations
{
    public class EntityFavouritePracticesConfigurations : BaseEntityConfiguration<EntityFavouritePractices>
    {
        public override void Configure(EntityTypeBuilder<EntityFavouritePractices> builder)
        {
            base.Configure(builder);
            builder.HasIndex(ef => new { ef.EntityId, ef.FavouritePracticeId }).IsUnique();

            builder.HasOne(ef => ef.Entity)
                   .WithMany(e => e.Entities)
                   .HasForeignKey(ef => ef.EntityId);

            builder.HasOne(ef => ef.FavouritePractice)
                   .WithMany(e => e.FavouritePractices)
                   .HasForeignKey(ef => ef.FavouritePracticeId);
            builder.Ignore(e => e.Name);
        }
    }
}