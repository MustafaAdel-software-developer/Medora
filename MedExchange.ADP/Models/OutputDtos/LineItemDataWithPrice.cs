namespace MedExchange.ADP.Models.OutputDtos
{
    public record LineItemDataWithPrice
    {
        //create object list from line item data
        public List<LineItemData> LineItems { get; set; }
    }
}