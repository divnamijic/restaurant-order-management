using AbySalto.Junior.Infrastructure.Database;
using AbySalto.Junior.Models;
using Microsoft.EntityFrameworkCore;

namespace AbySalto.Junior.Services
{
    /// <summary>
    /// Service for managing menu items in the restaurant order management system.
    /// This service provides methods to retrieve menu items from the database.
    /// </summary>
    /// <param name="dbContext"></param>
    public class MenuItemService(IApplicationDbContext dbContext)
    {
        // Create a private readonly field to hold the database context instance
        private readonly IApplicationDbContext _dbContext = dbContext;

        /// <summary>
        /// Retrieves all menu items from the database.
        /// </summary>
        /// <returns>A list of all menu items.</returns>
        public async Task<List<MenuItem>> GetMenuItems()
        {
            return await _dbContext.MenuItems.AsNoTracking().ToListAsync();

        }//end of GetMenuItems

        /// <summary>
        /// Retrieves a menu item by its ID from the database.
        /// </summary>
        /// <param name="id">The ID of the menu item to retrieve.</param>
        /// <returns>The menu item with the specified ID, or null if not found.</returns>
        public async Task<MenuItem?> GetMenuItemById(int id)
        {
            return await _dbContext.MenuItems.FindAsync(id);
        }//end of GetMenuItemById

    }//enf of MenuItemService
}