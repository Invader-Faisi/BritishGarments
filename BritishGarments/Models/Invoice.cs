namespace BritishGarments.Models
{
    public partial class Invoice
    {
        public int InvoiceId { get; set; }
        public int TotalAmount { get; set; }
        public int CreatedBy { get; set; } 
        // Navigation properties
        public User? User { get; set; }
    }
}
