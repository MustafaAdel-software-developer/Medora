using System.ComponentModel.DataAnnotations;

namespace Medora.ADP.Models.InputDtos
{
    public record RetrieveStripePrice
    {
        [Required]
        public string PriceId { get; set; }
    }
}