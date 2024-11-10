using System.ComponentModel.DataAnnotations;

namespace MedExchange.ADP.Models.InputDtos
{
    public record AttachCardToCustomer
    {
        [Required]
        public string CustomerId { get; set; }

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