using System.ComponentModel.DataAnnotations;

namespace MedExchange.ADP.Models.InputDtos

{
    public record AddInternalPayment
    {
        [Required]
        public string CustomerId { set; get; }

        [Required]
        public string ReceiptEmail { set; get; }

        [Required]
        public string Description { set; get; }

        [Required]
        public string Currency { set; get; }

        [Required]
        public string paymentMethodId { set; get; }

        [Required]
        public decimal Amount { set; get; }

        [Required]
        public string RedirectUrl { set; get; }

        [Required]
        public string CaptureMethod { set; get; } = "manual";
        [Required]
        public string Name { set; get; }
        [Required]
        public string Email { set; get; }
        [Required]
        public string RequestKey { set; get; }
    }
}