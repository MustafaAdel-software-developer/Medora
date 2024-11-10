using System.ComponentModel.DataAnnotations;

namespace MedExchange.ADP.Models.InputDtos
{
    public record GetCustomerPaymentMethods
    {
        [Required]
        public string CustomerId { get; set; }

        [Required]
        public string Type { get; set; }
    }
}