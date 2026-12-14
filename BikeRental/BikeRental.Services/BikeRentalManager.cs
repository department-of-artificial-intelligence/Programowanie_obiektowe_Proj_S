using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Net.Mail;
using BikeRental.DAL;
using BikeRental.DTO;
using BikeRental.Extensions;
using BikeRental.Interfaces;
using BikeRental.Models;
using Microsoft.EntityFrameworkCore;

namespace BikeRental.Services;

public sealed class BikeRentalManager(
    IDbContextFactory<BikeRentalContext> contexts,
    IRentalPriceCalculator priceCalculator,
    TimeProvider clock)
{
    public IReadOnlyList<StationDto> GetStations()
    {
        using var db = contexts.CreateDbContext();
        return db.Stations.OrderBy(station => station.Id)
            .Select(station => new StationDto(station.Id, station.Name))
            .ToList();
    }

    public IReadOnlyList<StationInventoryDto> GetInventory()
    {
        using var db = contexts.CreateDbContext();
        return db.Stations.AsNoTracking().Include(station => station.Bikes).OrderBy(station => station.Id)
            .AsEnumerable()
            .Select(station => new StationInventoryDto(
                new StationDto(station.Id, station.Name),
                station.Bikes.OrderBy(bike => bike.Id).Select(bike => bike.ToDto()).ToList()))
            .ToList();
    }

    public IReadOnlyList<CustomerDto> GetCustomers()
    {
        using var db = contexts.CreateDbContext();
        return db.Customers.OrderBy(customer => customer.Id)
            .Select(customer => new CustomerDto(customer.Id, customer.Name, customer.Email))
            .ToList();
    }

    public IReadOnlyList<BikeDto> GetBikes()
    {
        using var db = contexts.CreateDbContext();
        return db.Bikes.AsNoTracking().OrderBy(bike => bike.Id)
            .AsEnumerable()
            .Select(bike => bike.ToDto())
            .ToList();
    }

    public IReadOnlyList<RentalDto> GetRentals(bool activeOnly = false)
    {
        using var db = contexts.CreateDbContext();
        IQueryable<Rental> rentals = db.Rentals;
        if (activeOnly)
            rentals = rentals.Where(rental => rental.ReturnStationId == null);

        return rentals.OrderBy(rental => rental.Id)
            .Select(rental => new RentalDto(
                rental.Id,
                rental.CustomerId,
                rental.Customer.Name,
                rental.Bike.Model,
                rental.StartStationId,
                rental.StartStation.Name,
                rental.ReturnStation == null ? null : rental.ReturnStation.Name,
                rental.Period.StartUtc,
                rental.Period.EndUtc,
                rental.TotalPrice))
            .ToList();
    }

    public int AddStation(string name)
    {
        var station = new RentalStation(Required(name, "Podaj nazwę punktu."));
        using var db = contexts.CreateDbContext();
        db.Stations.Add(station);
        db.SaveChanges();
        return station.Id;
    }

    public int AddCustomer(string name, string email)
    {
        name = Required(name, "Podaj imię i nazwisko klienta.");
        email = Required(email, "Podaj adres e-mail.");
        if (!MailAddress.TryCreate(email, out var address) || address.Address != email)
            throw new ArgumentException("Podaj poprawny adres e-mail.");

        var customer = new Customer(name, address.Address);
        using var db = contexts.CreateDbContext();
        db.Customers.Add(customer);
        db.SaveChanges();
        return customer.Id;
    }

    public int AddBike(string model, decimal pricePerHour, BikeType type, int stationId)
    {
        model = Required(model, "Podaj model roweru.");
        if (pricePerHour <= 0m || decimal.Round(pricePerHour, 2) != pricePerHour)
            throw new ArgumentException("Stawka musi być dodatnia i mieć najwyżej dwa miejsca po przecinku.");

        using var db = contexts.CreateDbContext();
        var station = FindStation(db, stationId);
        Bike bike = type switch
        {
            BikeType.City => new CityBike(model, pricePerHour, station.Id),
            BikeType.Mountain => new MountainBike(model, pricePerHour, station.Id),
            BikeType.Electric => new ElectricBike(model, pricePerHour, station.Id),
            _ => throw new ArgumentException("Wybierz prawidłowy typ roweru.")
        };

        db.Bikes.Add(bike);
        db.SaveChanges();
        return bike.Id;
    }

    public int RentBike(int customerId, int bikeId)
    {
        using var db = contexts.CreateDbContext();
        var customer = db.Customers.Find(customerId)
            ?? throw new InvalidOperationException("Nie znaleziono klienta.");
        var bike = db.Bikes.Find(bikeId)
            ?? throw new InvalidOperationException("Nie znaleziono roweru.");

        int stationId = bike.StationId
            ?? throw new InvalidOperationException("Ten rower jest już wypożyczony.");
        var station = FindStation(db, stationId);
        var rental = new Rental(customer, bike, station, clock.GetUtcNow().UtcDateTime);

        IRentable rentableBike = bike;
        rentableBike.Rent();
        db.Rentals.Add(rental);
        db.SaveChanges();
        return rental.Id;
    }

    public decimal ReturnBike(int rentalId, int stationId)
    {
        using var db = contexts.CreateDbContext();
        var rental = db.Rentals.Include(item => item.Bike).SingleOrDefault(item => item.Id == rentalId)
            ?? throw new InvalidOperationException("Nie znaleziono wypożyczenia.");
        if (!rental.IsActive)
            throw new InvalidOperationException("To wypożyczenie jest już zakończone.");

        var station = FindStation(db, stationId);
        var endUtc = clock.GetUtcNow().UtcDateTime;
        decimal total = priceCalculator.CalculatePrice(rental.Bike, endUtc - rental.Period.StartUtc);

        rental.Complete(station, endUtc, total);
        IRentable rentableBike = rental.Bike;
        rentableBike.Return(station.Id);
        db.SaveChanges();
        return total;
    }

    private static RentalStation FindStation(BikeRentalContext db, int id) =>
        db.Stations.Find(id) ?? throw new InvalidOperationException("Nie znaleziono punktu wypożyczeń.");

    private static string Required(string value, string message) =>
        string.IsNullOrWhiteSpace(value) ? throw new ArgumentException(message) : value.Trim();
}
