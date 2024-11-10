using System.ComponentModel.DataAnnotations;

namespace MedExchange.ADP.Models.InputDtos
{
    public record SearchProduct
    {
        [Required]
        public string name { get; set; }
        [Required]
        public bool active { get; set; }
    }
}