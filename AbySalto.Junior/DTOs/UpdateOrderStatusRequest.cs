using AbySalto.Junior.Models;
namespace AbySalto.Junior.DTOs
{
    public class UpdateOrderStatusRequest
    {
        public OrderStatus Status { get; set; } = OrderStatus.Pending;

    }

}