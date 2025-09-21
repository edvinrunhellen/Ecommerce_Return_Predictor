using Microsoft.EntityFrameworkCore;
using EcomReturnPredictor.Models;

namespace EcomReturnPredictor.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Order> Orders => Set<Order>();
    }
}

