using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BikeRental.Models;
using Microsoft.EntityFrameworkCore;

namespace BikeRental.DAL;

public class BikeRentalContext : DbContext
{
    public BikeRentalContext(DbContextOptions<BikeRentalContext> options)
        : base(options)
    {
    }
    public DbSet<Bike> Bikes => Set<Bike>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<RentalStation> Stations => Set<RentalStation>();
    public DbSet<Rental> Rentals => Set<Rental>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        var bikes = model.Entity<Bike>();
        bikes.Ignore(bike => bike.IsAvailable);
        bikes.Ignore(bike => bike.Type);
        bikes.HasDiscriminator<string>("BikeType")
            .HasValue<CityBike>("City")
            .HasValue<MountainBike>("Mountain")
            .HasValue<ElectricBike>("Electric");
        bikes.HasOne<RentalStation>().WithMany(station => station.Bikes).HasForeignKey(bike => bike.StationId)
            .OnDelete(DeleteBehavior.Restrict);
        model.Entity<RentalStation>().Navigation(station => station.Bikes).UsePropertyAccessMode(PropertyAccessMode.Field);
        bikes.Property(bike => bike.StationId).IsConcurrencyToken();

        var rentals = model.Entity<Rental>();
        rentals.Ignore(rental => rental.IsActive);
        rentals.HasOne(rental => rental.Bike).WithMany().OnDelete(DeleteBehavior.Restrict);
        rentals.HasOne(rental => rental.Customer).WithMany().OnDelete(DeleteBehavior.Restrict);
        rentals.HasOne(rental => rental.StartStation).WithMany().OnDelete(DeleteBehavior.Restrict);
        rentals.HasOne(rental => rental.ReturnStation).WithMany().OnDelete(DeleteBehavior.Restrict);
        rentals.Property(rental => rental.ReturnStationId).IsConcurrencyToken();
        rentals.HasIndex(rental => rental.BikeId).IsUnique().HasFilter("\"ReturnStationId\" IS NULL");
        rentals.OwnsOne(rental => rental.Period, period =>
        {
            period.Property(time => time.StartUtc).HasColumnName("StartUtc").HasConversion(
                value => value, value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
            period.Property(time => time.EndUtc).HasColumnName("EndUtc").HasConversion(
                value => value, value => DateTime.SpecifyKind(value!.Value, DateTimeKind.Utc));
        });
        rentals.Navigation(rental => rental.Period).IsRequired();

        model.Entity<RentalStation>().HasData(
            new { Id = 1, Name = "Dworzec Główny" },
            new { Id = 2, Name = "Park Miejski" });
        model.Entity<Customer>().HasData(
            new { Id = 1, Name = "Anna Kowalska", Email = "anna@example.com" },
            new { Id = 2, Name = "Jan Nowak", Email = "jan@example.com" });
        model.Entity<CityBike>().HasData(new { Id = 1, Model = "Rower miejski", PricePerHour = 5m, StationId = 1 });
        model.Entity<MountainBike>().HasData(new { Id = 2, Model = "Rower górski", PricePerHour = 8m, StationId = 1 });
        model.Entity<ElectricBike>().HasData(new { Id = 3, Model = "Rower elektryczny", PricePerHour = 7m, StationId = 2 });
    }
}
