using System.ComponentModel.DataAnnotations;

namespace MedExchange.ADP.Models.InputDtos
{
    public record CreateAccount
    {
        [Required]
        public string Type { get; set; }

        [Required]
        public string Country { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public bool CardPayment { get; set; }

        [Required]
        public bool Transfer { get; set; }
    }
}