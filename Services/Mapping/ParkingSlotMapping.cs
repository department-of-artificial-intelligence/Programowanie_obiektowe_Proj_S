using Model;
using Services.DTO;

namespace Services.Mapping;

public static class ParkingSlotMapping
{
    public static ParkingSlotDto ToDto(this ParkingSlot slot) =>
        new() { Id = slot.Id, ParkingLotId = slot.ParkingLotId, Number = slot.Number, Flags = slot.Flags };

    public static ParkingSlot ToEntity(this CreateParkingSlotDto dto) =>
        new() { ParkingLotId = dto.ParkingLotId, Number = dto.Number, Flags = dto.Flags };
}
