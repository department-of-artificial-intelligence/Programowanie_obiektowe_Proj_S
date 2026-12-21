using Services.DTO;

namespace Services;

public interface IParkingSlotService
{
    Task<List<ParkingSlotDto>> GetAll();
    Task<ParkingSlotDto> GetById(int id);
    Task<List<ParkingSlotDto>> GetByLot(int parkingLotId);
    Task<List<ParkingSlotDto>> GetFree(DateTime start, DateTime end, int? parkingLotId = null);
    Task<ParkingSlotDto> Create(CreateParkingSlotDto dto);
    Task<ParkingSlotDto> Update(int id, CreateParkingSlotDto dto);
    Task Delete(int id);
}
