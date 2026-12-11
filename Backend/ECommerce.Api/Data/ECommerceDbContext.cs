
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
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Payment> Payments => Set<Payment>();

    public DbSet<Inventory> Inventories => Set<Inventory>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // USER CONFIGURATION
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(x => x.UserId);

            entity.Property(x => x.FullName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.Email)
                .HasMaxLength(150)
                .IsRequired();

            entity.HasIndex(x => x.Email).IsUnique();

            entity.Property(x => x.PasswordHash)
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(x => x.Role)
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(x => x.CreatedAt)
                .HasColumnType("datetime2");

            entity.ToTable(t =>
                t.HasCheckConstraint(
                    "CK_Users_Role",
                    "[Role] IN ('Customer', 'Admin')"));
        });

        // CATEGORY CONFIGURATION
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(x => x.CategoryId);

            entity.Property(x => x.CategoryName)
                .HasMaxLength(100)
                .IsRequired();

            entity.HasIndex(x => x.CategoryName).IsUnique();

            entity.Property(x => x.Description)
                .HasMaxLength(500);
        });

        // PRODUCT CONFIGURATION
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(x => x.ProductId);

            entity.Property(x => x.ProductName)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(x => x.Description)
                .HasMaxLength(500);

            entity.Property(x => x.Price)
                .HasPrecision(18, 2);

            entity.Property(x => x.StockQuantity)
                .IsRequired();

            entity.Property(x => x.IsActive)
                .HasDefaultValue(true);

            entity.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Products_Price",
                    "[Price] >= 0");

                t.HasCheckConstraint(
                    "CK_Products_StockQuantity",
                    "[StockQuantity] >= 0");
            });

            entity.HasOne(x => x.Category)
                .WithMany(x => x.Products)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => x.CategoryId);
        });

        // CART CONFIGURATION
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

        // CART ITEM CONFIGURATION
        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.HasKey(x => x.CartItemId);

            // Prevent duplicate products in the same cart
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

        // ORDER CONFIGURATION
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(x => x.OrderId);

            entity.Property(x => x.ShippingFullName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.PhoneNumber)
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(x => x.AddressLine1)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(x => x.AddressLine2)
                .HasMaxLength(200);

            entity.Property(x => x.City)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.State)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.PostalCode)
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(x => x.Country)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.Subtotal)
                .HasPrecision(18, 2);

            entity.Property(x => x.ShippingFee)
                .HasPrecision(18, 2);

            entity.Property(x => x.TotalAmount)
                .HasPrecision(18, 2);

            entity.Property(x => x.Status)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(x => x.OrderDate)
                .HasColumnType("datetime2");

            // Order belongs to one user
            entity.HasOne(x => x.User)
                .WithMany(x => x.Orders)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => x.UserId);
            entity.HasIndex(x => x.OrderDate);

            entity.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Orders_Subtotal",
                    "[Subtotal] >= 0");

                t.HasCheckConstraint(
                    "CK_Orders_ShippingFee",
                    "[ShippingFee] >= 0");

                t.HasCheckConstraint(
                    "CK_Orders_TotalAmount",
                    "[TotalAmount] = [Subtotal] + [ShippingFee]");

                t.HasCheckConstraint(
                    "CK_Orders_Status",
                    "[Status] IN ('Pending', 'Confirmed', 'Processing', 'Shipped', 'Delivered', 'Cancelled')");
            });
        });

        // ORDER ITEM CONFIGURATION
        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(x => x.OrderItemId);

            entity.Property(x => x.ProductName)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(x => x.UnitPrice)
                .HasPrecision(18, 2);

            entity.Property(x => x.Quantity)
                .IsRequired();

            // Order has multiple order items
            entity.HasOne(x => x.Order)
                .WithMany(x => x.OrderItems)
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // Preserve product reference
            entity.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => x.OrderId);
            entity.HasIndex(x => x.ProductId);

            entity.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_OrderItems_UnitPrice",
                    "[UnitPrice] >= 0");

                t.HasCheckConstraint(
                    "CK_OrderItems_Quantity",
                    "[Quantity] >= 1");
            });
        });

        // PAYMENT CONFIGURATION
        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(x => x.PaymentId);

            entity.Property(x => x.PaymentMethod)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(x => x.Amount)
                .HasPrecision(18, 2);

            entity.Property(x => x.PaymentStatus)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(x => x.TransactionReference)
                .HasMaxLength(100);

            entity.Property(x => x.CreatedAt)
                .HasColumnType("datetime2");

            entity.Property(x => x.PaidAt)
                .HasColumnType("datetime2");

            // One payment per order
            entity.HasOne(x => x.Order)
                .WithOne(x => x.Payment)
                .HasForeignKey<Payment>(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(x => x.OrderId).IsUnique();

            entity.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Payments_Amount",
                    "[Amount] >= 0");

                t.HasCheckConstraint(
                    "CK_Payments_Status",
                    "[PaymentStatus] IN ('Pending', 'Successful', 'Failed', 'Refunded')");

                t.HasCheckConstraint(
                    "CK_Payments_Method",
                    "[PaymentMethod] IN ('UPI', 'Card', 'CashOnDelivery')");
            });
        });

        // INVENTORY CONFIGURATION
        modelBuilder.Entity<Inventory>(entity =>
        {
            entity.HasKey(x => x.InventoryId);

            entity.Property(x => x.MovementType)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(x => x.Notes)
                .HasMaxLength(250);

            entity.Property(x => x.CreatedAt)
                .HasColumnType("datetime2");

            entity.HasOne(x => x.Product)
                .WithMany(x => x.InventoryTransactions)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => x.ProductId);
            entity.HasIndex(x => x.CreatedAt);

            entity.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Inventories_StockAfter",
                    "[StockAfter] >= 0");

                t.HasCheckConstraint(
                    "CK_Inventories_MovementType",
                    "[MovementType] IN ('StockIn', 'StockOut', 'Adjustment')");
            });
        });

    }
}
