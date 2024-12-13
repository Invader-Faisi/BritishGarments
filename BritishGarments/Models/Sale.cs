namespace BritishGarments.Models
{
    public partial class Sale
    {
        public int SaleId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public int InvoiceId { get; set; }
        public int SoldBy { get; set; }

        public Product? Product { get; set; }
        public Invoice? Invoice { get; set; }
        public User? Seller { get; set; }
    }
}
