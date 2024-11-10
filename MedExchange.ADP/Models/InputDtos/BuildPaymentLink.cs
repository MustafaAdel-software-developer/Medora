using MedExchange.ADP.Models.InputDtos;
using System.ComponentModel.DataAnnotations;

namespace MedExchange.ADP.Models.InputDtos
{
    public record BuildPaymentLink
    {
        [Required]
        public string Description { get; set; }

        [Required]
        public string SuccessUrl { get; set; }

        public string? CancelUrl { get; set; }

        [Required]
        public string CaptureMethod { get; set; }

        [Required]
        public string Mode { get; set; }
        [Required]
        public List<SessionLineItems> SessionLineItems { get; set; }
    }
}