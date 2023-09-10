namespace MedExchange.DAL.EntityConfigurations
{
    public class NotesConfigurations : BaseEntityConfiguration<Notes>
    {
        public override void Configure(EntityTypeBuilder<Notes> builder)
        {
            base.Configure(builder);
            builder.Property(e => e.IsEnabled).HasDefaultValue(true);
        }
    }
}