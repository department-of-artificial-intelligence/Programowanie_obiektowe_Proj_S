using Services;
using Services.DTO;

namespace Tests;

public class ReservationServiceTests
{
    private static CreateReservationDto Booking(int startHour, int endHour, int slotId = 1) =>
        new() { ParkingSlotId = slotId, CustomerId = 1, Start = TestDb.At(startHour), End = TestDb.At(endHour) };

    [Fact]
    public async Task Create_SavesReservation()
    {
        var service = new ReservationService(TestDb.Create());

        var created = await service.Create(Booking(10, 12));

        Assert.True(created.Id > 0);
        Assert.Equal(TestDb.At(12), (await service.GetById(created.Id)).End);
    }

    [Fact]
    public async Task Create_OverlappingTimeRange_Throws()
    {
        var service = new ReservationService(TestDb.Create());
        await service.Create(Booking(10, 12));

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.Create(Booking(11, 13)));
    }

    [Fact]
    public async Task Create_BackToBack_IsAllowed()
    {
        var service = new ReservationService(TestDb.Create());
        await service.Create(Booking(10, 12));

        await service.Create(Booking(12, 14)); // starts exactly when the first one ends
        await service.Create(Booking(8, 10));  // ends exactly when the first one starts

        Assert.Equal(3, (await service.GetAll()).Count);
    }

    [Fact]
    public async Task Create_EndNotAfterStart_Throws()
    {
        var service = new ReservationService(TestDb.Create());

        await Assert.ThrowsAsync<ArgumentException>(() => service.Create(Booking(12, 12)));
    }

    [Fact]
    public async Task Create_UnknownSlot_Throws()
    {
        var service = new ReservationService(TestDb.Create());

        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.Create(Booking(10, 12, slotId: 99)));
    }

    [Fact]
    public async Task Update_CanOverlapItsOwnOldTimeRange()
    {
        var service = new ReservationService(TestDb.Create());
        var created = await service.Create(Booking(10, 12));

        var updated = await service.Update(created.Id, Booking(11, 13));

        Assert.Equal(TestDb.At(11), updated.Start);
    }

    [Fact]
    public async Task Delete_RemovesReservation()
    {
        var service = new ReservationService(TestDb.Create());
        var created = await service.Create(Booking(10, 12));

        await service.Delete(created.Id);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.GetById(created.Id));
    }
}
