using System.ComponentModel.DataAnnotations;

namespace MedExchange.ADP.Models.InputDtos
{
    public record AddStripePrice
    {
        [Required]
        public string Currency { get; set; }

        [Required]
        public long UnitAmount { get; set; }

        [Required]
        public string Name { get; set; }
    }
}