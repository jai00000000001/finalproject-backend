using Microsoft.EntityFrameworkCore;
using TruYum.Api.Models;

namespace TruYum.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        

        // ✅ Menu Item hierarchy
        public DbSet<MenuItem> MenuItems => Set<MenuItem>();
        public DbSet<Beverage> Beverages => Set<Beverage>();
        public DbSet<Starter> Starters => Set<Starter>();
        public DbSet<MainCourse> MainCourses => Set<MainCourse>();
        public DbSet<Snack> Snacks => Set<Snack>();

        // ✅ Orders
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();

        // ✅ Users & Carts
        public DbSet<User> Users => Set<User>();
        public DbSet<Cart> Carts => Set<Cart>();
        public DbSet<CartItem> CartItems => Set<CartItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 🔹 TPT Mapping for MenuItem inheritance
            modelBuilder.Entity<MenuItem>().ToTable("MenuItems");
            modelBuilder.Entity<Beverage>().ToTable("Beverages");
            modelBuilder.Entity<Starter>().ToTable("Starters");
            modelBuilder.Entity<MainCourse>().ToTable("MainCourses");
            modelBuilder.Entity<Snack>().ToTable("Snacks");

            // 🔹 Cart → CartItems (Cascade delete)
            modelBuilder.Entity<Cart>()
                .HasMany(c => c.Items)
                .WithOne(i => i.Cart!)
                .HasForeignKey(i => i.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            // 🔹 Order → OrderItems (Cascade delete)
            modelBuilder.Entity<Order>()
                .HasMany(o => o.Items)
                .WithOne(i => i.Order!)
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // (Optional) Configure decimal precision for prices
            modelBuilder.Entity<MenuItem>()
                .Property(m => m.Price)
                .HasColumnType("decimal(10,2)");

            modelBuilder.Entity<OrderItem>()
                .Property(i => i.Price)
                .HasColumnType("decimal(10,2)");
            
    }
    }
}
