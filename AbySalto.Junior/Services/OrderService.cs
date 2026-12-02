using AbySalto.Junior.Infrastructure.Database;
namespace AbySalto.Junior.Services
{

    public class OrderService(IApplicationDbContext dbContext)
    {
        private readonly IApplicationDbContext _dbContext = dbContext;

        // TO-DO - Implement methods for order management (e.g., CreateOrder, GetOrderById, UpdateOrderStatus, etc.)
    }

}