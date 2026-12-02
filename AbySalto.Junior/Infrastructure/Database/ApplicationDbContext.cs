using Microsoft.EntityFrameworkCore;
using AbySalto.Junior.Models;

namespace AbySalto.Junior.Infrastructure.Database
{

    public class ApplicationDbContext : DbContext, IApplicationDbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }

        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<OrderItem> OrderItems { get; set; } = null!;
        public DbSet<MenuItem> MenuItems { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

            modelBuilder.Entity<MenuItem>().HasData(
                new MenuItem { Id = 1, Name = "Margherita Pizza", Price = 8.50m },
            new MenuItem { Id = 2, Name = "Cheeseburger", Price = 7.00m },
            new MenuItem { Id = 3, Name = "Caesar Salad", Price = 6.50m },
            new MenuItem { Id = 4, Name = "Lemonade", Price = 2.50m },
            new MenuItem { Id = 5, Name = "Tiramisu", Price = 4.00m }
);
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}
