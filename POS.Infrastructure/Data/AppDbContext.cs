using Microsoft.EntityFrameworkCore;
using POS.Domain.Entities;

namespace POS.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    
    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Shift> Shifts { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<Promotion> Promotions { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Sku).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Barcode).HasMaxLength(50);
            entity.HasIndex(e => e.Sku).IsUnique();
            entity.HasIndex(e => e.Barcode);
            entity.HasOne(e => e.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.OwnsOne(e => e.Price, p =>
            {
                p.Property(pp => pp.Amount).HasColumnName("PriceAmount").HasPrecision(18, 2);
                p.Property(pp => pp.Currency).HasColumnName("PriceCurrency");
            });
        });
        
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.OrderNumber).IsRequired().HasMaxLength(50);
            entity.HasIndex(e => e.OrderNumber).IsUnique();
            entity.HasOne(e => e.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(e => e.CustomerId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.Employee)
                .WithMany(ee => ee.Shifts)
                .HasForeignKey(e => e.EmployeeId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.Shift)
                .WithMany(s => s.Orders)
                .HasForeignKey(e => e.ShiftId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.Promotion)
                .WithMany(p => p.Orders)
                .HasForeignKey(e => e.PromotionId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.OwnsOne(e => e.Subtotal, m =>
            {
                m.Property(mm => mm.Amount).HasColumnName("Subtotal").HasPrecision(18, 2);
                m.Property(mm => mm.Currency).HasColumnName("SubtotalCurrency");
            });
            entity.OwnsOne(e => e.TaxAmount, m =>
            {
                m.Property(mm => mm.Amount).HasColumnName("TaxAmount").HasPrecision(18, 2);
                m.Property(mm => mm.Currency).HasColumnName("TaxAmountCurrency");
            });
            entity.OwnsOne(e => e.DiscountAmount, m =>
            {
                m.Property(mm => mm.Amount).HasColumnName("DiscountAmount").HasPrecision(18, 2);
                m.Property(mm => mm.Currency).HasColumnName("DiscountAmountCurrency");
            });
            entity.OwnsOne(e => e.TotalAmount, m =>
            {
                m.Property(mm => mm.Amount).HasColumnName("TotalAmount").HasPrecision(18, 2);
                m.Property(mm => mm.Currency).HasColumnName("TotalAmountCurrency");
            });
        });
        
        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(e => e.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.OwnsOne(e => e.UnitPrice, p =>
            {
                p.Property(pp => pp.Amount).HasColumnName("UnitPrice").HasPrecision(18, 2);
                p.Property(pp => pp.Currency).HasColumnName("UnitPriceCurrency");
            });
            entity.OwnsOne(e => e.TotalPrice, p =>
            {
                p.Property(pp => pp.Amount).HasColumnName("TotalPrice").HasPrecision(18, 2);
                p.Property(pp => pp.Currency).HasColumnName("TotalPriceCurrency");
            });
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Color).HasMaxLength(20);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.HasIndex(e => e.PhoneNumber);
            entity.HasIndex(e => e.Email);
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
            entity.HasIndex(e => e.Username).IsUnique();
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
        });

        modelBuilder.Entity<Shift>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Employee)
                .WithMany(ee => ee.Shifts)
                .HasForeignKey(e => e.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Order)
                .WithMany(o => o.Payments)
                .HasForeignKey(e => e.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.Property(e => e.ReferenceNumber).HasMaxLength(100);
            entity.Property(e => e.CardLast4Digits).HasMaxLength(4);
            entity.Property(e => e.ApprovalCode).HasMaxLength(50);
        });

        modelBuilder.Entity<Promotion>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
        });
    }
}
