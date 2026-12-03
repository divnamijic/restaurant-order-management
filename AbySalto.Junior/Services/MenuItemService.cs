using AbySalto.Junior.Infrastructure.Database;
using AbySalto.Junior.Models;
using Microsoft.EntityFrameworkCore;
using AbySalto.Junior.DTOs;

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
            return await _dbContext.MenuItems.ToListAsync();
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


        /// <summary>
        /// Creates a new menu item in the database based on the provided request data. 
        /// </summary>
        /// <param name="request">The request containing the DTO for the new menu item.</param>
        /// <returns>The created menu item.</returns>
        public async Task<MenuItem> CreateMenuItem(
            CreateMenuItemRequest request)
        {
            var menuItem = new MenuItem
            {
                Name = request.Name,
                Price = request.Price
            };

            _dbContext.MenuItems.Add(menuItem);
            await _dbContext.SaveChangesAsync();

            return menuItem;
        }//end of createMenuItem


        public async Task<MenuItem?> UpdateMenuItem(int id, MenuItem updatedMenuItem)
        {
            var existingMenuItem = await _dbContext.MenuItems.FindAsync(id);
            if (existingMenuItem == null)
            {
                return null;
            }

            existingMenuItem.Name = updatedMenuItem.Name;
            existingMenuItem.Price = updatedMenuItem.Price;

            await _dbContext.SaveChangesAsync();
            return existingMenuItem;
        }//end of UpdateMenuItem



        /// <summary>
        /// Deletes a menu item from the database based on its ID.  
        /// </summary>
        /// <param name="id">The ID of the menu item to delete.</param>
        /// <returns>True if the menu item was successfully deleted, false otherwise.</returns>
        public async Task<bool> DeleteMenuItem(int id)
        {
            var menuItem = await _dbContext.MenuItems.FindAsync(id);
            if (menuItem == null)
            {
                return false;
            }

            _dbContext.MenuItems.Remove(menuItem);
            await _dbContext.SaveChangesAsync();
            return true;
        }//end of DeleteMenuItem


    }//enf of MenuItemService
}