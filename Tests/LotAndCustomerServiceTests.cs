using Services;
using Services.DTO;

namespace Tests;

public class LotAndCustomerServiceTests
{
    [Fact]
    public async Task ParkingLot_CreateUpdateDelete()
    {
        var lots = new ParkingLotService(TestDb.Create());

        var created = await lots.Create(new CreateParkingLotDto { Name = "New lot", Address = "Somewhere 1" });
        await lots.Update(created.Id, new CreateParkingLotDto { Name = "Renamed lot" });
        Assert.Equal("Renamed lot", (await lots.GetById(created.Id)).Name);

        await lots.Delete(created.Id);
        await Assert.ThrowsAsync<KeyNotFoundException>(() => lots.GetById(created.Id));
    }

    [Fact]
    public async Task ParkingLot_DeleteWithSlots_Throws()
    {
        var lots = new ParkingLotService(TestDb.Create());

        await Assert.ThrowsAsync<InvalidOperationException>(() => lots.Delete(1));
    }

    [Fact]
    public async Task Customer_EmptyEmail_Throws()
    {
        var customers = new CustomerService(TestDb.Create());

        await Assert.ThrowsAsync<ArgumentException>(() =>
            customers.Create(new CreateCustomerDto { FirstName = "Jan", LastName = "Nowak", Email = " " }));
    }

    [Fact]
    public async Task Customer_DeleteWithReservations_Throws()
    {
        var db = TestDb.Create();
        await new ReservationService(db).Create(
            new CreateReservationDto { ParkingSlotId = 1, CustomerId = 1, Start = TestDb.At(10), End = TestDb.At(12) });

        await Assert.ThrowsAsync<InvalidOperationException>(() => new CustomerService(db).Delete(1));
    }
}
