using Microsoft.AspNetCore.Mvc;
using AbySalto.Junior.Models;
using AbySalto.Junior.Services;
using AbySalto.Junior.DTOs;

namespace AbySalto.Junior.Controllers
{

    /// <summary>
    /// Controller for managing menu items in the restaurant order management system.
    /// This controller provides endpoints to retrieve, create, update, and delete menu items.
    /// </summary>
    /// <param name="menuItemService">Service for managing menu items.</param>    [ApiController]
    [Route("api/[controller]")]
    public class MenuItemsController(MenuItemService menuItemService) : ControllerBase
    {
        private readonly MenuItemService _menuItemService = menuItemService;
        /// <summary>
        /// Retrieves all menu items from the database.
        /// </summary>
        /// <returns>A collection of MenuItem objects.</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MenuItem>>> GetMenuItems()
        {
            var menuItems = await _menuItemService.GetMenuItems();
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
            var menuItem = await _menuItemService.GetMenuItemById(id);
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
            var menuItem = await _menuItemService.CreateMenuItem(request);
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
            var updatedMenuItem = await _menuItemService.UpdateMenuItem(id, new MenuItem
            {
                Name = request.Name,
                Price = request.Price
            });

            if (updatedMenuItem == null)
            {
                return NotFound();
            }

            return Ok(updatedMenuItem);
        }//end of UpdateMenuItem


        /// <summary>
        /// Deletes a menu item by its ID from the database.    
        /// </summary>
        /// <param name="id">The ID of the menu item to delete.</param>
        /// <returns>True if the menu item was successfully deleted, false otherwise.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMenuItem(int id)
        {
            var deleted = await _menuItemService.DeleteMenuItem(id);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }//end of MenuItemsController
}//end of namespace