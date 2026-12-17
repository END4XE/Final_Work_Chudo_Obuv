namespace ChudoObuv.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public int UserId { get; set; }
        public string ClientFullName { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
    }
}
