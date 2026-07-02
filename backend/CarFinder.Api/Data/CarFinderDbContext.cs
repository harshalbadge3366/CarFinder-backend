using CarFinder.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CarFinder.Api.Data;

public sealed class CarFinderDbContext(DbContextOptions<CarFinderDbContext> options)
    : DbContext(options)
{
    public DbSet<Car> Cars => Set<Car>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var car = modelBuilder.Entity<Car>();

        car.ToTable("Cars");
        car.HasKey(entity => entity.Id);
        car.Property(entity => entity.Brand).HasMaxLength(80).IsRequired();
        car.Property(entity => entity.Model).HasMaxLength(100).IsRequired();
        car.Property(entity => entity.Variant).HasMaxLength(120).IsRequired();
        car.Property(entity => entity.Price).HasPrecision(18, 2);
        car.Property(entity => entity.FuelType)
            .HasConversion<string>()
            .HasMaxLength(20);
        car.Property(entity => entity.Transmission)
            .HasConversion<string>()
            .HasMaxLength(20);
        car.Property(entity => entity.Mileage).HasPrecision(8, 2);
        car.Property(entity => entity.SafetyRating).HasPrecision(3, 1);
        car.Property(entity => entity.UserRating).HasPrecision(3, 1);
        car.Property(entity => entity.BodyType)
            .HasConversion<string>()
            .HasMaxLength(20);
        car.Property(entity => entity.Engine).HasMaxLength(120).IsRequired();
        car.Property(entity => entity.ImageUrl).HasMaxLength(500).IsRequired();
        car.Property(entity => entity.Description)
            .HasMaxLength(1200)
            .IsRequired();
    }
}
