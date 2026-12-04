using AbySalto.Junior.Infrastructure.Database;
using AbySalto.Junior.Models;
using Microsoft.EntityFrameworkCore;
using AbySalto.Junior.DTOs;
namespace AbySalto.Junior.Services

{

    public class OrderService(IApplicationDbContext dbContext)
    {
        private readonly IApplicationDbContext _dbContext = dbContext;


        /// <summary>
        /// Retrieves all orders from the database.
        /// </summary>
        /// <returns></returns>
        public async Task<List<Order>> GetOrders()
        {
            return await _dbContext.Orders
                .Include(order => order.Items)
                .OrderByDescending(order => order.OrderTime)
                .ToListAsync();
        }

        /// <summary>
        /// Retrieves an order by its ID from the database.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Order?> GetOrderById(int id)
        {
            return await _dbContext.Orders.FindAsync(id);
        }//end of GetOrderById



        /// <summary>
        /// Creates a new order in the database based on the provided request data. 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public async Task<Order> CreateOrder(CreateOrderRequest request)
        {
            // 1. Collect the menu item IDs
            var menuItemIds = request.Items
                .Select(item => item.MenuItemId)
                .Distinct()
                .ToList();

            // 2. Retrieve all selected menu items in one database query
            var menuItems = await _dbContext.MenuItems
                .Where(menuItem => menuItemIds.Contains(menuItem.Id))
                .ToDictionaryAsync(menuItem => menuItem.Id);

            // 3. Check that all requested menu items exist
            if (menuItems.Count != menuItemIds.Count)
            {
                throw new ArgumentException("One or more menu items do not exist.");
            }
            if (!Enum.IsDefined(typeof(Currency), request.Currency))
                throw new ArgumentException("Invalid currency.");

            // 4. Create the order items using database information
            var orderItems = request.Items.Select(item =>
            {
                var menuItem = menuItems[item.MenuItemId];

                return new OrderItem
                {
                    MenuItemId = menuItem.Id,
                    ItemName = menuItem.Name,
                    Quantity = item.Quantity,
                    Price = menuItem.Price
                };
            }).ToList();

            // 5. Calculate the order total
            var totalAmount = orderItems.Sum(item => item.TotalPrice);

            // 6. Create the order
            var order = new Order
            {
                CustomerName = request.CustomerName,
                PaymentMethod = request.PaymentMethod,
                DeliveryAddress = request.DeliveryAddress,
                ContactPhone = request.ContactPhone,
                Note = request.Note,
                Items = orderItems,
                Currency = request.Currency,
                Status = OrderStatus.Pending,
                OrderTime = DateTime.Now,
                TotalAmount = totalAmount
            };

            // 7. Save the order and its items
            _dbContext.Orders.Add(order);

            await _dbContext.SaveChangesAsync();

            return order;
        }//end of CreateOrder


        public async Task<Order?> UpdateOrderStatus(
    int id, UpdateOrderStatusRequest request)
        {
            var order = await _dbContext.Orders.FindAsync(id);

            if (order == null)
                return null;

            order.Status = request.Status;

            await _dbContext.SaveChangesAsync();

            return order;
        }//end of UpdateOrderStatus


        public async Task<List<Order>> GetSortedOrders(string sortBy)
        {
            var query = _dbContext.Orders
                .Include(order => order.Items)
                .AsQueryable();

            query = sortBy switch
            {
                "highest" => query.OrderByDescending(order => order.TotalAmount),
                "lowest" => query.OrderBy(order => order.TotalAmount),
                _ => query.OrderByDescending(order => order.OrderTime)
            };

            return await query.ToListAsync();
        }


    }//end of OrderService
}//end of namespace