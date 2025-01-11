namespace MedExchange.BAL.Domains.PaymentMethods.Dtos
{
    public class PaymentReceiptItemsDto
    {
        public string Name { get; set; }
        public decimal Charge { get; set; }
        public int Unit {  get; set; }
    }
}
