using Services.DTO;

namespace Services;

public interface IReservationService
{
    Task<List<ReservationDto>> GetAll();
    Task<ReservationDto> GetById(int id);
    Task<List<ReservationDto>> GetByCustomer(int customerId);
    Task<ReservationDto> Create(CreateReservationDto dto);
    Task<ReservationDto> Update(int id, CreateReservationDto dto);
    Task Delete(int id);
}
