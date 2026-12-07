using Microsoft.EntityFrameworkCore;
using ECommerce.Api.Entities;

namespace ECommerce.Api.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(c => c.CategoryId);

            entity.HasIndex(c => c.CategoryName).IsUnique();

            entity.Property(c => c.CategoryName)
                  .HasMaxLength(100)
                  .IsRequired();

            entity.Property(c => c.Description)
                  .HasMaxLength(250);

            entity.Property(c => c.IsActive)
                  .HasDefaultValue(true);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(p => p.ProductId);

            entity.Property(p => p.ProductName)
                  .HasMaxLength(150)
                  .IsRequired();

            entity.Property(p => p.Description)
                  .HasMaxLength(500);

            entity.Property(p => p.SKU)
                  .HasMaxLength(50)
                  .IsRequired();

            entity.HasIndex(p => p.SKU).IsUnique();

            entity.Property(p => p.Price)
                  .HasPrecision(18, 2);

            entity.Property(p => p.StockQuantity)
                  .HasDefaultValue(0);

            entity.Property(p => p.CreatedAt)
                  .HasDefaultValueSql("SYSUTCDATETIME()");

            entity.Property(p => p.IsActive)
                  .HasDefaultValue(true);

            entity.HasOne(p => p.Category)
                  .WithMany(c => c.Products)
                  .HasForeignKey(p => p.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}