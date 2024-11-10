using System.ComponentModel.DataAnnotations;
namespace MedExchange.ADP.Models.InputDtos
{
    /// <summary>
    /// Represents a data transfer object (DTO) for creating a product with a price.
    /// </summary>
    public record CreateProductWithPrice
    {
        /// <summary>
        /// Gets or sets the name of the product.
        /// </summary>
        [Required]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the description of the product.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the product is active.
        /// </summary>
        [Required]
        public bool Active { get; set; } = true;

        /// <summary>
        /// Gets or sets the currency of the product's price (default is USD).
        /// </summary>
        [Required]
        public string Currency { get; set; } = "USD";

        /// <summary>
        /// Gets or sets the amount of the product's price.
        /// </summary>
        [Required]
        public decimal Amount { get; set; }
        public string Id { get; set; }
    }

}