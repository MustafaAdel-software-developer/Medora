using System.ComponentModel.DataAnnotations;

namespace Medora.ADP.Models.InputDtos
{
    public record RetrieveCustomerById
    {
        [Required]
        public string PaymentIntentId { get; set; }
    }
}