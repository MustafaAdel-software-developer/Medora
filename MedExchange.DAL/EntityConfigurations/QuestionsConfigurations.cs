namespace MedExchange.DAL.EntityConfigurations
{
    public class QuestionsConfigurations : BaseEntityConfiguration<Questions>
    {
        public override void Configure(EntityTypeBuilder<Questions> builder)
        {
            base.Configure(builder);
            builder.HasKey(x => x.Id);
            builder.Ignore(x => x.Name);
        }
    }
}
