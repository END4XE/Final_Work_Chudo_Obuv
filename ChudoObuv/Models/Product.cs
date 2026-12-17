namespace ChudoObuv.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string SubcategoryName { get; set; } = string.Empty;
        public string ManufacturerName { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string ImageFile { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Composition { get; set; } = string.Empty;
        public decimal BasePrice { get; set; }
        public decimal FinalPrice { get; set; }
        public bool HasDiscount { get; set; }
        public int TotalQuantity { get; set; }

        public string QuantityLabel => TotalQuantity > 5 ? "много" : "мало";
    }
}
