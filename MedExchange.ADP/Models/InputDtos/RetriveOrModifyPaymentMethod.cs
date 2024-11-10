using System.ComponentModel.DataAnnotations;

namespace MedExchange.ADP.Models.InputDtos
{
    public record RetriveOrModifyPaymentMethod
    {
        [Required]
        public string PaymentMethodId { get; set; }
    }
}