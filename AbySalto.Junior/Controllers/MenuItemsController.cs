using Microsoft.AspNetCore.Mvc;
using AbySalto.Junior.Models;
using AbySalto.Junior.Services;

namespace AbySalto.Junior.Controllers
{

    /// <summary>
    /// Controller for managing menu items in the restaurant order management system.
    /// This controller provides endpoints to retrieve, create, update, and delete menu items.
    /// </summary>
    /// <param name="menuItemService">Service for managing menu items.</param>
    [ApiController]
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




    }//end of MenuItemsController
}//end of namespace