using DAL;
using Microsoft.EntityFrameworkCore;
using Model;
using Model.Enums;

namespace Tests;

public static class TestDb
{
    // A fresh in-memory database for every test, already containing:
    //   parking lot 1 with slots 1 and 2, parking lot 2 with slot 3, and customer 1.
    public static AppDbContext Create()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var db = new AppDbContext(options);

        db.ParkingLots.AddRange(
            new ParkingLot { Id = 1, Name = "Lot 1" },
            new ParkingLot { Id = 2, Name = "Lot 2" });
        db.ParkingSlots.AddRange(
            new ParkingSlot { Id = 1, ParkingLotId = 1, Number = "A1", Flags = SlotFlags.Standard },
            new ParkingSlot { Id = 2, ParkingLotId = 1, Number = "A2", Flags = SlotFlags.WithCharging },
            new ParkingSlot { Id = 3, ParkingLotId = 2, Number = "B1", Flags = SlotFlags.Standard });
        db.Customers.Add(new Customer { Id = 1, FirstName = "Anna", LastName = "Kowalska", Email = "anna@example.com" });
        db.SaveChanges();

        return db;
    }

    public static DateTime At(int hour) => new(2027, 1, 15, hour, 0, 0);
}
