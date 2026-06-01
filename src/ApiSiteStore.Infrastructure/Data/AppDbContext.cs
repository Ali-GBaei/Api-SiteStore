using ApiSiteStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApiSiteStore.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.HasIndex(x => x.Email).IsUnique();
            entity.Property(x => x.Email).HasMaxLength(256);
            entity.Property(x => x.FullName).HasMaxLength(128);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(x => x.Name).HasMaxLength(256);
            entity.Property(x => x.Price).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "گوشی هوشمند", Description = "مدل جدید با حافظه 256GB", Price = 25990000, ImageUrl = "https://dkstatics-public.digikala.com/digikala-products/phone.jpg" },
            new Product { Id = 2, Name = "لپ‌تاپ", Description = "مناسب برنامه‌نویسی و طراحی", Price = 48990000, ImageUrl = "https://dkstatics-public.digikala.com/digikala-products/laptop.jpg" },
            new Product { Id = 3, Name = "هدفون بی‌سیم", Description = "نویزکنسلینگ فعال", Price = 4990000, ImageUrl = "https://dkstatics-public.digikala.com/digikala-products/headphone.jpg" }
        );
    }
}
