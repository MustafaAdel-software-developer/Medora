using System.ComponentModel.DataAnnotations;

namespace MedExchange.ADP.Models.InputDtos
{
    public record AddStripeCustomer
    {
        [Required]
        public string Email { get; set; }

        [Required]
        public string Name { get; set; }

        // Include individual credit card details
        [Required]
        public string CardNumber { get; set; }

        [Required]
        public long ExpiryMonth { get; set; }

        [Required]
        public long ExpiryYear { get; set; }

        [Required]
        public string Cvc { get; set; }

        [Required]
        public string type { get; set; }
    }
}