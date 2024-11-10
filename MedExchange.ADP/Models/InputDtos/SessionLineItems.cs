using System.ComponentModel.DataAnnotations;

namespace MedExchange.ADP.Models.InputDtos
{
    public record SessionLineItems
    {
        [Required]
        public string PriceId { get; set; }
        [Required]
        public long Quantity { get; set; }

    }
}
