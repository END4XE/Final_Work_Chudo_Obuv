namespace ChudoObuv.Models
{
    public class StockItem
    {
        public int StockItemId { get; set; }
        public int ProductId { get; set; }
        public decimal SizeValue { get; set; }
        public int Quantity { get; set; }

        public override string ToString()
        {
            return $"{SizeValue:0.#} (доступно: {Quantity} пар)";
        }
    }
}
