using System.ComponentModel.DataAnnotations;

namespace Medora.ADP.Models.InputDtos
{
    public record RetriveOrModifyPaymentMethod
    {
        [Required]
        public string PaymentMethodId { get; set; }
    }
}