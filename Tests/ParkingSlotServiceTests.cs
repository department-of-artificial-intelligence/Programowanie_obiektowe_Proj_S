using Services;
using Services.DTO;

namespace Tests;

public class ParkingSlotServiceTests
{
    [Fact]
    public async Task GetFree_SkipsSlotsWithOverlappingReservation()
    {
        var db = TestDb.Create();
        await new ReservationService(db).Create(
            new CreateReservationDto { ParkingSlotId = 1, CustomerId = 1, Start = TestDb.At(10), End = TestDb.At(12) });
        var slots = new ParkingSlotService(db);

        var free = await slots.GetFree(TestDb.At(11), TestDb.At(13));
        var freeInLot2 = await slots.GetFree(TestDb.At(11), TestDb.At(13), parkingLotId: 2);

        Assert.Equal(new[] { 2, 3 }, free.Select(s => s.Id).Order().ToArray());
        Assert.Equal(3, Assert.Single(freeInLot2).Id);
    }

    [Fact]
    public async Task GetFree_SlotIsFreeAgainWhenReservationEnds()
    {
        var db = TestDb.Create();
        await new ReservationService(db).Create(
            new CreateReservationDto { ParkingSlotId = 1, CustomerId = 1, Start = TestDb.At(10), End = TestDb.At(12) });

        var free = await new ParkingSlotService(db).GetFree(TestDb.At(12), TestDb.At(14));

        Assert.Equal(3, free.Count);
    }

    [Fact]
    public async Task Create_UnknownParkingLot_Throws()
    {
        var slots = new ParkingSlotService(TestDb.Create());

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            slots.Create(new CreateParkingSlotDto { ParkingLotId = 99, Number = "X1" }));
    }

    [Fact]
    public async Task Delete_SlotWithReservations_Throws()
    {
        var db = TestDb.Create();
        await new ReservationService(db).Create(
            new CreateReservationDto { ParkingSlotId = 1, CustomerId = 1, Start = TestDb.At(10), End = TestDb.At(12) });

        await Assert.ThrowsAsync<InvalidOperationException>(() => new ParkingSlotService(db).Delete(1));
    }
}
