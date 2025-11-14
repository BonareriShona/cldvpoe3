using System;

namespace ABCRetailers.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string CustomerUsername { get; set; } = string.Empty;
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public DateTime OrderDateUtc { get; set; } = DateTime.UtcNow;
        public OrderStatus Status { get; set; } = OrderStatus.Submitted;

        // Calculated property
        public decimal TotalAmount => UnitPrice * Quantity;
    }

    public enum OrderStatus
    {
        Submitted,
        Processing,
        Completed,
        Cancelled
    }
}