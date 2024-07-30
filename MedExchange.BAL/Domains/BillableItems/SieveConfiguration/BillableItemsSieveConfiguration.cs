namespace MedExchange.BAL.Domains.BillableItem.SieveConfiguration
{
    public class BillableItemsSieveConfiguration : ISieveConfiguration
    {
        public void Configure(SievePropertyMapper mapper)
        {
            mapper.Property<BillableItems>(e => e.Hcpcs)
                    .CanFilter();
            mapper.Property<BillableItems>(e => e.ShortDescription)
                  .CanFilter();

            mapper.Property<BillableItems>(e => e.LongDescription)
                    .CanFilter();
            mapper.Property<BillableItems>(e => e.Description)
                  .CanFilter();

            mapper.Property<BillableItemsForReadDto>(e => e.Hcpcs)
                    .CanFilter();
            mapper.Property<BillableItemsForReadDto>(e => e.ShortDescription)
                  .CanFilter();

            mapper.Property<BillableItemsForReadDto>(e => e.LongDescription)
                   .CanFilter();
            mapper.Property<BillableItemsForReadDto>(e => e.Description)
                  .CanFilter();

        }
    }
}
