using ABCRetailers.Models;
using Microsoft.EntityFrameworkCore;

namespace ABCRetailers.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Cart> Cart { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure User entity
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UserId);
                entity.Property(e => e.UserName)
                    .IsRequired()
                    .HasMaxLength(50);
                entity.Property(e => e.Password)
                    .IsRequired()
                    .HasMaxLength(255);
                entity.Property(e => e.Role)
                    .IsRequired()
                    .HasMaxLength(20)
                    .HasDefaultValue("Customer");
                entity.Property(e => e.Email)
                    .HasMaxLength(255);
                entity.Property(e => e.Name)
                    .HasMaxLength(100);
                entity.Property(e => e.Surname)
                    .HasMaxLength(100);
                entity.Property(e => e.ShippingAddress)
                    .HasMaxLength(500);
            });

            // Configure Order entity (FIXED)
            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.CustomerUsername)
                    .IsRequired()
                    .HasMaxLength(50);
                entity.Property(e => e.ProductName)
                    .IsRequired()
                    .HasMaxLength(100);
                entity.Property(e => e.Status)
                    .HasConversion<string>()  // Convert enum to string in database
                    .HasMaxLength(20)
                    .HasDefaultValue(OrderStatus.Submitted); // Use the enum value, not string
            });

            // Configure Cart entity
            modelBuilder.Entity<Cart>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.CustomerUsername)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            // Configure Product entity
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.ProductId);
                entity.Property(e => e.ProductName)
                    .IsRequired()
                    .HasMaxLength(100);
                entity.Property(e => e.Description)
                    .HasMaxLength(2000);
                entity.Property(e => e.ImageUrl)
                    .HasMaxLength(500);
            });
        }
    }
}