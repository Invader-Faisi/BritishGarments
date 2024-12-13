namespace BritishGarments.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public int UserId { get; set; }
        public int ProductId { get; set; }
        public int TotalQuantity { get; set; }
        public int TotalAmount { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string OrderStatus { get; set; } = string.Empty;

        // Navigation properties
        public User? User { get; set; }
        public Product? Product { get; set; }
    }

}
