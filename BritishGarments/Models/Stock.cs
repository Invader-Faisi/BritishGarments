namespace BritishGarments.Models
{
    public partial class Stock
    {
        public int StockId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public int AddedBy { get; set; } 

        public Product? Product { get; set; } 
        public User? User { get; set; }
    }
}
