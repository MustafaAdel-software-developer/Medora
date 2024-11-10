using System.ComponentModel.DataAnnotations;

namespace MedExchange.ADP.Models.InputDtos
{
    public record UpdateStripeProduct
    {
        [Required]
        public string Name { get; set; }
        public string? Description { get; set; }

        [Required]
        public bool Active { get; set; }
        public string Id { get; set; }
    }
}
