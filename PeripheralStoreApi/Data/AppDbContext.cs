using Microsoft.EntityFrameworkCore;
using PeripheralStoreApi.Models;

namespace PeripheralStoreApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Peripheral> Peripherals { get; set; }
    }
}
