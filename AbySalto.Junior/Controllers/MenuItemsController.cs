using Microsoft.AspNetCore.Mvc;
using AbySalto.Junior.Infrastructure.Database;
using AbySalto.Junior.Models;
using AbySalto.Junior.DTOs;
using Microsoft.EntityFrameworkCore;

namespace AbySalto.Junior.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MenuItemsController(IApplicationDbContext context) : ControllerBase
    {
        private readonly IApplicationDbContext _context = context;


        /// <summary>
        /// Retrieves all menu items from the database.
        /// </summary>
        /// <returns>A collection of MenuItem objects.</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MenuItem>>> GetAllMenuItems()
        {
            var menuItems = await _context.MenuItems.ToListAsync();
            return Ok(menuItems);
        }//end of GetAllMenuItems


        /// <summary>
        /// Retrieves a menu item by its ID from the database.  
        /// </summary>
        /// <param name="id"></param>
        /// <returns>The requested MenuItem, or null if it doesn't exist.</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<MenuItem>> GetMenuItemById(int id)
        {
            var menuItem = await _context.MenuItems.FindAsync(id);
            if (menuItem == null)
            {
                return NotFound();
            }
            return Ok(menuItem);
        }//end of GetMenuItemById


        [HttpPost]
        public async Task<ActionResult<MenuItem>> CreateMenuItem([FromBody] CreateMenuItemRequest request)
        {
            var menuItem = new MenuItem
            {
                Name = request.Name,
                Price = request.Price
            };
            _context.MenuItems.Add(menuItem);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetMenuItemById), new { id = menuItem.Id }, menuItem);
        }

    }//end of MenuItemsController
}//end of namespace