namespace MedExchange.DAL.EntityConfigurations
{
    public class EntityNotesConfigurations : BaseEntityConfiguration<EntityNotes>
    {
        public override void Configure(EntityTypeBuilder<EntityNotes> builder)
        {
            base.Configure(builder);
            builder.Ignore(en => en.Name);
            builder.Property(en => en.IsEnabled).HasDefaultValue(true);
        }
    }
}
