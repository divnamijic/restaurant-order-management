namespace AbySalto.Junior.Models
{
    public class Order
    {
        public int Id { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        public PaymentMethod PaymentMethod { get; set; }

        public DateTime OrderTime { get; set; } = DateTime.UtcNow;

        public string DeliveryAddress { get; set; } = string.Empty;

        public string ContactPhone { get; set; } = string.Empty;

        public string? Note { get; set; }

        public List<OrderItem> Items { get; set; } = new();

        public Currency Currency { get; set; } = Currency.EUR;

        public decimal TotalAmount { get; set; }
    }
}