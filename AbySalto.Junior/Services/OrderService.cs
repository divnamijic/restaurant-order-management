using AbySalto.Junior.Infrastructure.Database;
using AbySalto.Junior.Models;
using Microsoft.EntityFrameworkCore;
namespace AbySalto.Junior.Services

{

    public class OrderService(IApplicationDbContext dbContext)
    {
        private readonly IApplicationDbContext _dbContext = dbContext;


        /// <summary>
        /// Retrieves all orders from the database.
        /// </summary>
        /// <returns></returns>
        public async Task<List<Order>> GetAllOrders()
        {
            return await _dbContext.Orders.ToListAsync();
        }

        /// <summary>
        /// Retrieves an order by its ID from the database.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Order?> GetOrderById(int id)
        {
            return await _dbContext.Orders.FindAsync(id);
        }




        // TO-DO - Implement methods for order management (e.g., CreateOrder, GetOrderById, UpdateOrderStatus, etc.)

    }

}