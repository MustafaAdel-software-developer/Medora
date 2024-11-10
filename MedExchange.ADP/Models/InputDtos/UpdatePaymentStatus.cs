using System.ComponentModel.DataAnnotations;

namespace MedExchange.ADP.Models.InputDtos
{
    public record UpdatePaymentStatus
    {
        [Required]
        public string IntentId { get; set; }
        public long? Amount { get; set; }
    }
}