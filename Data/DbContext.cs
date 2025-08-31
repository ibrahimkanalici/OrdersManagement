using Microsoft.EntityFrameworkCore;
using siparisYonetim.Models;
namespace siparisYonetim.Data
{
    public class SiparisYonetimContext : DbContext
    {

        public SiparisYonetimContext(DbContextOptions<SiparisYonetimContext> options) : base(options) { }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(oi => oi.ProductId);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.Items)
                .HasForeignKey(oi => oi.OrderId);


            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Laptop", Price = 50000, Stock = 10 },
                new Product { Id = 2, Name = "Telefon", Price = 70000, Stock = 20 },
                new Product { Id = 3, Name = "Kulaklık", Price = 1000, Stock = 50 }
            );
        }

    }
}
