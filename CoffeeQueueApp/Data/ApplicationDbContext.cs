using Microsoft.EntityFrameworkCore;
using CoffeeQueueApp.Models;

namespace CoffeeQueueApp.Data
{
    // DbContext = EF Core's manager for database operations
    // It tracks entities and saves them to the database
    public class ApplicationDbContext : DbContext
    {
        // Constructor used to pass database connection options
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Tables in the database
        public DbSet<CoffeeOrder> CoffeeOrders => Set<CoffeeOrder>();
        public DbSet<Barista> Baristas => Set<Barista>();
    }
}