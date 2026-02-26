using Microsoft.EntityFrameworkCore;
using WebDigitalDirectory.Data.Entities;

namespace WebDigitalDirectory.Data
{
    public class DigitalDirectoryDbContext : DbContext
    {
        public DigitalDirectoryDbContext(DbContextOptions<DigitalDirectoryDbContext> options) : base(options)
        {

        }
        public DbSet<Cake> Cake { get; set; }
        public DbSet<ServiceMaster> ServiceMaster { get; set; }

        public DbSet<UserMaster> UserMaster { get; set; }

        public DbSet<CategoryMaster> CategoryMaster { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Cake>()
                .Property(c => c.Price)
                .HasPrecision(18, 2);
        }
    }
}
