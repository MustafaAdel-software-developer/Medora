namespace MedExchange.DAL.EntityConfigurations
{
    public class EntityConfigurations : BaseEntityConfiguration<Entity>
    {
        public override void Configure(EntityTypeBuilder<Entity> builder)
        {
            base.Configure(builder);
            builder.HasMany(e => e.JoiningRequests)
                .WithOne(j => j.Entity)
                .HasForeignKey(j => j.EntityId)
                .HasPrincipalKey(e => e.Id);
            builder
                .HasMany(e => e.Invitations)
                .WithOne(i => i.Entity)
                .HasForeignKey(i => i.EntityId)
                .HasPrincipalKey(e => e.Id);
            builder
                .HasMany(e => e.CardInfos)
                .WithOne(c => c.Entity)
                .HasForeignKey(c => c.EntityId)
                .HasPrincipalKey(e => e.Id);
            builder
                .HasMany(e => e.BankAccountInfos)
                .WithOne(b => b.Entity)
                .HasForeignKey(b => b.EntityId)
                .HasPrincipalKey(e => e.Id);
            builder
                .HasMany(e => e.ExternalProviders)
                .WithOne(b => b.Entity)
                .HasForeignKey(b => b.EntityId)
                .HasPrincipalKey(e => e.Id);

            builder
                .HasMany(e => e.Locations)
                .WithOne(l => l.Entity)
                .HasForeignKey(l => l.EntityId)
                .HasPrincipalKey(e => e.Id);
            builder
                .HasMany(e => e.Services)
                .WithOne(s => s.Entity)
                .HasForeignKey(s => s.EntityId)
                .HasPrincipalKey(e => e.Id);
            builder
                .HasMany(e => e.SavedServices)
                .WithOne(ef => ef.Entity)
                .HasForeignKey(ef => ef.EntityId)
                .HasPrincipalKey(e => e.Id);
            builder
                .HasMany(e => e.EntityNotes)
                .WithOne(en => en.Entity)
                .HasForeignKey(en => en.EntityId)
                .HasPrincipalKey(e => e.Id);

            builder.HasMany(e => e.Orders)
              .WithOne(j => j.Entity)
              .HasForeignKey(j => j.OrderedEntityId)
              .HasPrincipalKey(e => e.Id);

            builder.HasMany(e => e.Questions)
            .WithOne(j => j.Entity)
            .HasForeignKey(j => j.EntityId)
            .HasPrincipalKey(e => e.Id);

            builder.HasMany(e => e.BillableItems)
            .WithOne(bi => bi.Entity)
            .HasForeignKey(bi => bi.EntityId)
            .HasPrincipalKey(e => e.Id);

            builder.HasMany(e => e.EntityDocuments)
            .WithOne(ed => ed.Entity)
            .HasForeignKey(ed => ed.EntityId)
            .HasPrincipalKey(e => e.Id);
            builder.Property(e => e.SupplyFees).HasDefaultValue(8);
            builder.Ignore(e => e.BillableItemsDefaultFees);
            builder.Property(e => e.IsEnabled).HasDefaultValue(true);
            builder.Property(e => e.IsHidden).HasDefaultValue(false);
            builder.Property(e => e.IsRenderingEnabled).HasDefaultValue(true);
        }
    }
}