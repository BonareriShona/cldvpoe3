namespace ABCRetailers.Models
{
    public class Cart
    {
        public int Id { get; set; }
        public string CustomerUsername { get; set; } = string.Empty;
        public int ProductId { get; set; }
        public int Quantity { get; set; }

        // Add navigation property
        public Product Product { get; set; } = null!;
    }
}