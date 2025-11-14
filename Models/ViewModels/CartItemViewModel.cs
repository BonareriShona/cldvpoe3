using System.ComponentModel.DataAnnotations;

namespace ABCRetailers.ViewModels
{
    public class CartItemViewModel
    {
        [Required(ErrorMessage = "Customer username is required.")]
        [Display(Name = "Customer Username")]
        public string CustomerUsername { get; set; } = string.Empty;

        [Required(ErrorMessage = "Product ID is required.")]
        [Display(Name = "Product ID")]
        public string ProductId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100.")]
        [Display(Name = "Quantity")]
        public int Quantity { get; set; }
    }
}