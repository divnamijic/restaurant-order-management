using Microsoft.AspNetCore.Mvc;
using AbySalto.Junior.Services;
using AbySalto.Junior.Models;
using AbySalto.Junior.DTOs;
namespace AbySalto.Junior.Controllers
{
    /// <summary>
    /// Controller for managing restaurant-related operations in the restaurant order management system.
    /// This controller provides endpoints to retrieve restaurant information.
    /// </summary>

    [ApiController]
    [Route("api/[controller]")]
    public class RestaurantController(OrderService orderService) : ControllerBase
    {
        private readonly OrderService _orderService = orderService;

        /// <summary>
        /// Retrieves all orders from the database.
        /// </summary>
        /// <returns>A collection of Order objects.</returns>
        [HttpGet("orders")]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
        {
            var orders = await _orderService.GetOrders();
            return Ok(orders);
        }//end of GetOrders

        /// <summary>
        /// Retrieves a specific order by its ID from the database.
        /// </summary>
        /// <param name="id">The ID of the order to retrieve.</param>
        /// <returns>The requested Order, or null if it doesn't exist.</returns>
        [HttpGet("orders/{id}")]
        public async Task<ActionResult<Order>> GetOrderById(int id)
        {
            var order = await _orderService.GetOrderById(id);
            if (order == null)
            {
                return NotFound();
            }
            return Ok(order);
        }//end of GetOrderById

        [HttpPost("orders")]
        public async Task<ActionResult<Order>> CreateOrder(CreateOrderRequest request)
        {
            try
            {
                var order = await _orderService.CreateOrder(request);
                return CreatedAtAction(nameof(GetOrderById), new { id = order.Id }, order);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }//end of CreateOrder


        [HttpPut("orders/{id}/status")]
        public async Task<ActionResult<Order>> UpdateOrderStatus(int id, UpdateOrderStatusRequest request)
        {
            var order = await _orderService.UpdateOrderStatus(id, request);
            if (order == null)
            {
                return NotFound();
            }
            return Ok(order);
        }//end of UpdateOrderStatus

        [HttpGet("orders/sorted")]
        public async Task<ActionResult<IEnumerable<Order>>> GetSortedOrders(
            [FromQuery] string sortBy = "newest")
        {
            var orders = await _orderService.GetSortedOrders(sortBy);
            return Ok(orders);
        }//end of GetSortedOrders

    }//end of RestaurantController

}//end of namespace