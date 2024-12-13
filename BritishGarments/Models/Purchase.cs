namespace BritishGarments.Models
{
    public partial class Purchase
    {
        public int PurchaseId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public int VendorId { get; set; }
        public int PurchasedBy { get; set; }

        // Navigation properties
        public Product? Product { get; set; } 
        public Vendor? Vendor { get; set; } 
        public User? User { get; set; }
    }
}
