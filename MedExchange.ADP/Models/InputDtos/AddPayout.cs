using System.ComponentModel.DataAnnotations;

namespace MedExchange.ADP.Models.InputDtos
{
    public record AddPayout
    {
        [Required]
        public long Amount { get; set; }

        [Required]
        public string Currency { get; set; }

        [Required]
        public string DestenationId { get; set; }
    }
}