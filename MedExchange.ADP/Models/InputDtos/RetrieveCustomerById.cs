using System.ComponentModel.DataAnnotations;

namespace MedExchange.ADP.Models.InputDtos
{
    public record RetrieveCustomerById
    {
        [Required]
        public string PaymentIntentId { get; set; }
    }
}