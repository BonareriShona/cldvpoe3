using System.ComponentModel.DataAnnotations;

namespace ABCRetailers.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        [Required]
        public string ProductName { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public int StockAvailable { get; set; }

        public string? ImageUrl { get; set; }
    }
}