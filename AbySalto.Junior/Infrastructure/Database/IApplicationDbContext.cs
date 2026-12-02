using Microsoft.EntityFrameworkCore;
using AbySalto.Junior.Models;

namespace AbySalto.Junior.Infrastructure.Database
{
    public interface IApplicationDbContext
    {
        DbSet<Order> Orders { get; set; }
        DbSet<OrderItem> OrderItems { get; set; }
        DbSet<MenuItem> MenuItems { get; set; }
    
        Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default);
    }

}
