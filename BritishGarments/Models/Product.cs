namespace BritishGarments.Models
{
    public partial class Product
    {
        public int ProductId { get; set; }
        public int CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;        
        public int Price { get; set; }
        public byte[] ProductImage { get; set; } = null!;

        public Category? Category { get; set; }
    }
}
