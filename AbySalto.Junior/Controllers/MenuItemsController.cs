using Microsoft.AspNetCore.Mvc;
using AbySalto.Junior.Infrastructure.Database;
using AbySalto.Junior.Models;
using AbySalto.Junior.DTOs;
using Microsoft.EntityFrameworkCore;

namespace AbySalto.Junior.Controllers
{

    /// <summary>
    /// Controller for managing menu items in the restaurant order management system.
    /// This controller provides endpoints to retrieve, create, update, and delete menu items.
    /// </summary>
    /// <param name="context">The application database context.</param>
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
        public async Task<ActionResult<IEnumerable<MenuItem>>> GetMenuItems()
        {
            var menuItems = await _context.MenuItems.ToListAsync();
            return Ok(menuItems);
        }//end of GetMenuItems


        /// <summary>
        /// Retrieves a menu item by its ID from the database.  
        /// </summary>
        /// <param name="id">The ID of the menu item to retrieve.</param>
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


        /// <summary>
        /// Creates a new menu item in the database based on the provided request data.
        /// </summary>
        /// <param name="request">The DTO request containing the new menu item data.</param>
        /// <returns>The created MenuItem object.</returns>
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
        }//end of CreateMenuItem


        /// <summary>
        /// Updates an existing menu item in the database based on the provided ID and request data.
        /// </summary>
        /// <param name="id">ID of the menu item to update.</param>
        /// <param name="request">The DTO request containing the updated menu item data.</param>
        /// <returns>The updated MenuItem object.</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMenuItem(int id, [FromBody] UpdateMenuItemRequest request)
        {
            var existingMenuItem = await _context.MenuItems.FindAsync(id);
            if (existingMenuItem == null)
            {
                return NotFound();
            }

            existingMenuItem.Name = request.Name;
            existingMenuItem.Price = request.Price;

            await _context.SaveChangesAsync();
            return Ok(existingMenuItem);
        }//end of UpdateMenuItem


        /// <summary>
        /// Deletes a menu item by its ID from the database.    
        /// </summary>
        /// <param name="id">The ID of the menu item to delete.</param>
        /// <returns>True if the menu item was successfully deleted, false otherwise.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMenuItem(int id)
        {
            var existingMenuItem = await _context.MenuItems.FindAsync(id);
            if (existingMenuItem == null)
            {
                return NotFound();
            }

            _context.MenuItems.Remove(existingMenuItem);
            await _context.SaveChangesAsync();
            return Ok();
        }//end of DeleteMenuItem
    }//end of MenuItemsController
}//end of namespace