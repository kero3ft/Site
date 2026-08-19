using Microsoft.EntityFrameworkCore;
using TentRental.Web.Models;

namespace TentRental.Web.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Tent> Tents => Set<Tent>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("Categories");
            entity.HasIndex(x => x.Slug).IsUnique();
            entity.Property(x => x.NameAr).IsRequired().HasMaxLength(100);
            entity.Property(x => x.NameEn).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Slug).IsRequired().HasMaxLength(80);
        });

        modelBuilder.Entity<Tent>(entity =>
        {
            entity.ToTable("Tents");
            entity.Property(x => x.DailyRate).HasColumnType("decimal(10,2)");
            entity.HasOne(x => x.Category)
                .WithMany(x => x.Tents)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("Customers");
            entity.HasIndex(x => x.Phone);
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.ToTable("Bookings");
            entity.Property(x => x.TotalAmount).HasColumnType("decimal(12,2)");
            entity.HasOne(x => x.Customer)
                .WithMany(x => x.Bookings)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Tent)
                .WithMany(x => x.Bookings)
                .HasForeignKey(x => x.TentId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.TentId, x.StartDate, x.EndDate });
        });
    }
}
