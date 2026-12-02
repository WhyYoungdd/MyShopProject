using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }

        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        //  НОВЫЕ DbSet 
        public DbSet<Address> Addresses { get; set; }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Связь Cart → CartItem (1 : N, каскадное удаление)
            modelBuilder.Entity<Cart>()
                .HasMany(c => c.Items)
                .WithOne(i => i.Cart)
                .HasForeignKey(i => i.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            // Связь Order → OrderItem (1 : N, каскадное удаление)
            modelBuilder.Entity<Order>()
                .HasMany(o => o.Items)
                .WithOne(i => i.Order)
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            //  НОВОЕ: Order → Payment (1 : N, каскадное удаление) 
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Order)
                .WithMany()
                .HasForeignKey(p => p.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // Decimal: явно указываем тип для PostgreSQL
            modelBuilder.Entity<Order>()
                .Property(o => o.SubTotal).HasColumnType("numeric(18,2)");
            modelBuilder.Entity<Order>()
                .Property(o => o.Discount).HasColumnType("numeric(18,2)");
            modelBuilder.Entity<Order>()
                .Property(o => o.Total).HasColumnType("numeric(18,2)");
            modelBuilder.Entity<OrderItem>()
                .Property(i => i.Price).HasColumnType("numeric(18,2)");

            //  НОВОЕ: Payment.Amount — decimal 
            modelBuilder.Entity<Payment>()
                .Property(p => p.Amount).HasColumnType("numeric(18,2)");
        }
    }
}