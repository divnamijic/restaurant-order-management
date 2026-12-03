using AbySalto.Junior.Models;
namespace AbySalto.Junior.DTOs
{
    public class CreateOrderRequest
    {
        public string CustomerName { get; set; } = string.Empty;
        public PaymentMethod PaymentMethod { get; set; }
        public string DeliveryAddress { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public string? Note { get; set; }
        public List<CreateOrderItemRequest> Items { get; set; } = new();
        public Currency Currency { get; set; } = Currency.EUR;

    }

}