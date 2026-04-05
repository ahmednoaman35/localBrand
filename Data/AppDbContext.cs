using BlvckDistrict.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BlvckDistrict.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User>      Users      { get; set; }
    public DbSet<Product>   Products   { get; set; }
    public DbSet<Category>  Categories { get; set; }
    public DbSet<Order>     Orders     { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(u => u.Email).IsUnique();

            // ✅ هنا بنعمل seed للمستخدم admin
            e.HasData(
                new User
                {
                    Id = 12,
                    Name = "Super Admin",
                    Email = "admin@example.com",
                    PasswordHash = "hashedpassword", // حط hash حقيقي لكلمة السر
                    Role = "admin",
                    CreatedAt = DateTime.UtcNow
                }
            );
        });

        // ── Product ───────────────────────────────────────
        modelBuilder.Entity<Product>(e =>
        {
            e.Property(p => p.Price).HasColumnType("decimal(10,2)");
            e.Property(p => p.OldPrice).HasColumnType("decimal(10,2)");
            e.HasOne(p => p.Category)
             .WithMany(c => c.Products)
             .HasForeignKey(p => p.CategoryId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ── Order ─────────────────────────────────────────
        modelBuilder.Entity<Order>(e =>
        {
            e.Property(o => o.Total).HasColumnType("decimal(10,2)");
            e.HasOne(o => o.User)
             .WithMany(u => u.Orders)
             .HasForeignKey(o => o.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ── OrderItem ─────────────────────────────────────
        modelBuilder.Entity<OrderItem>(e =>
        {
            e.Property(oi => oi.UnitPrice).HasColumnType("decimal(10,2)");
            e.HasOne(oi => oi.Order)
             .WithMany(o => o.Items)
             .HasForeignKey(oi => oi.OrderId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(oi => oi.Product)
             .WithMany()
             .HasForeignKey(oi => oi.ProductId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ── Seed categories ───────────────────────────────
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Tops",        Slug = "tops"        },
            new Category { Id = 2, Name = "Bottoms",     Slug = "bottoms"     },
            new Category { Id = 3, Name = "Outerwear",   Slug = "outerwear"   },
            new Category { Id = 4, Name = "Headwear",    Slug = "headwear"    },
            new Category { Id = 5, Name = "Accessories", Slug = "accessories" }
        );
    }
}
