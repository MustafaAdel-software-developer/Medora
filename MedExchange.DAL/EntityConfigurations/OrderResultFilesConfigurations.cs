namespace MedExchange.DAL.EntityConfigurations
{
    public class OrderResultFilesConfigurations : BaseEntityConfiguration<OrderFiles>
    {
        public override void Configure(EntityTypeBuilder<OrderFiles> builder)
        {
            base.Configure(builder);
            builder.Ignore(o => o.Name);
        }
    }
}