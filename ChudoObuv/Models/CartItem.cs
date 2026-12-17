namespace ChudoObuv.Models
{
    public class CartItem
    {
        public int StockItemId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ManufacturerName { get; set; } = string.Empty;
        public decimal SizeValue { get; set; }
        public int Quantity { get; set; }
        public int MaxAvailable { get; set; }
        public decimal UnitPrice { get; set; }

        public decimal LineTotal => Quantity * UnitPrice;
    }
}
