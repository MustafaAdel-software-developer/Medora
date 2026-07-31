using System.ComponentModel.DataAnnotations;

namespace Medora.ADP.Models.InputDtos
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