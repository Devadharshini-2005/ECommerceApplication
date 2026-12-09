using ECommerce.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Data;

public class ECommerceDbContext(DbContextOptions<ECommerceDbContext> options)
    : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(x => x.UserId);
            entity.Property(x => x.FullName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(150).IsRequired();
            entity.HasIndex(x => x.Email).IsUnique();
            entity.Property(x => x.PasswordHash).HasMaxLength(255).IsRequired();
            entity.Property(x => x.Role).HasMaxLength(20).IsRequired();
            entity.Property(x => x.CreatedAt).HasColumnType("datetime2");
            entity.ToTable(t => t.HasCheckConstraint(
                "CK_Users_Role", "[Role] IN ('Customer', 'Admin')"));
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(x => x.CategoryId);
            entity.Property(x => x.CategoryName).HasMaxLength(100).IsRequired();
            entity.HasIndex(x => x.CategoryName).IsUnique();
            entity.Property(x => x.Description).HasMaxLength(500);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(x => x.ProductId);
            entity.Property(x => x.ProductName).HasMaxLength(150).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(500);
            entity.Property(x => x.Price).HasPrecision(18, 2);
            entity.Property(x => x.StockQuantity).IsRequired();
            entity.Property(x => x.IsActive).HasDefaultValue(true);
            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Products_Price", "[Price] >= 0");
                t.HasCheckConstraint("CK_Products_StockQuantity", "[StockQuantity] >= 0");
            });
            entity.HasOne(x => x.Category)
                .WithMany(x => x.Products)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => x.CategoryId);
        });


        modelBuilder.Entity<Cart>(entity =>
        {
            entity.HasKey(x => x.CartId);

            // One cart per user
            entity.HasIndex(x => x.UserId).IsUnique();

            entity.HasOne(x => x.User)
                .WithOne(x => x.Cart)
                .HasForeignKey<Cart>(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Property(x => x.CreatedAt)
                .HasColumnType("datetime2");

            entity.Property(x => x.UpdatedAt)
                .HasColumnType("datetime2");
        });

        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.HasKey(x => x.CartItemId);

            // Prevent duplicate product rows in the same cart
            entity.HasIndex(x => new { x.CartId, x.ProductId })
                .IsUnique();

            entity.HasIndex(x => x.ProductId);

            entity.HasOne(x => x.Cart)
                .WithMany(x => x.CartItems)
                .HasForeignKey(x => x.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(x => x.AddedAt)
                .HasColumnType("datetime2");

            entity.ToTable(t =>
                t.HasCheckConstraint(
                    "CK_CartItems_Quantity",
                    "[Quantity] >= 1"));
        });


    }
}
