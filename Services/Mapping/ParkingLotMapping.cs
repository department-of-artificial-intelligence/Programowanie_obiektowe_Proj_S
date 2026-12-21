using Model;
using Services.DTO;

namespace Services.Mapping;

public static class ParkingLotMapping
{
    public static ParkingLotDto ToDto(this ParkingLot lot) =>
        new() { Id = lot.Id, Name = lot.Name, Address = lot.Address };

    public static ParkingLot ToEntity(this CreateParkingLotDto dto) =>
        new() { Name = dto.Name, Address = dto.Address };
}
