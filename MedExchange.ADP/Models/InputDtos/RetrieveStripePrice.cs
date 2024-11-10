using System.ComponentModel.DataAnnotations;

namespace MedExchange.ADP.Models.InputDtos
{
    public record RetrieveStripePrice
    {
        [Required]
        public string PriceId { get; set; }
    }
}