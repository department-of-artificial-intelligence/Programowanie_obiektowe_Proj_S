using Services.DTO;

namespace Services;

public interface IParkingLotService
{
    Task<List<ParkingLotDto>> GetAll();
    Task<ParkingLotDto> GetById(int id);
    Task<ParkingLotDto> Create(CreateParkingLotDto dto);
    Task<ParkingLotDto> Update(int id, CreateParkingLotDto dto);
    Task Delete(int id);
}
