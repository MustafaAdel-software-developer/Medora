using System.ComponentModel.DataAnnotations;

namespace Medora.ADP.Models.InputDtos
{
    public record SearchProduct
    {
        [Required]
        public string name { get; set; }
        [Required]
        public bool active { get; set; }
    }
}