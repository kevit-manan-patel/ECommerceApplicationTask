using ECommerceApplicationTask.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ECommerceApplicationTask.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) :base(options)
        {

        }

        public DbSet<Product> Products { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<CartItem> CartItems { get; set; }

        public DbSet<Cart> Carts { get; set; }

        public DbSet<OrderItem> OrderItems { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {

            base.OnModelCreating(builder);


            builder.Entity<ApplicationUser>()
                .HasOne(u => u.Cart)
                .WithOne(ct => ct.User)
                .HasForeignKey<Cart>(ct => ct.UserId);


            builder.Entity<ApplicationUser>()
                .HasMany(u => u.Orders)
                .WithOne(o => o.User)
                .HasForeignKey(o => o.UserId);

            builder.Entity<Cart>()
                .HasMany(ct => ct.CartItems)
                .WithOne(cti => cti.Cart)
                .HasForeignKey(cti => cti.CartId);

            builder.Entity<Product>()
                .HasMany(p => p.CartItems)
                .WithOne(ct => ct.Product)
                .HasForeignKey(ct => ct.ProductId);


            builder.Entity<Product>()
                .HasMany(p => p.OrderItems)
                .WithOne(o => o.Product)
                .HasForeignKey(o => o.ProductId);


            builder.Entity<Order>()
                .HasMany(o => o.OrderItems)
                .WithOne(oi => oi.Order)
                .HasForeignKey(oi => oi.OrderId);

            builder.Entity<Order>()
                .Property(o => o.TotalOrderAmount)
                .HasPrecision(18, 2);

            builder.Entity<OrderItem>()
                .Property(oi => oi.UnitPrice)
                .HasPrecision(18, 2);

            builder.Entity<Product>()
                .Property(p => p.ProductRating)
                .HasPrecision(2, 1);


        }
    }
}
