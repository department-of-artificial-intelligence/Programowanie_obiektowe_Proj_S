using Services.DTO;

namespace Services;

public interface ICustomerService
{
    Task<List<CustomerDto>> GetAll();
    Task<CustomerDto> GetById(int id);
    Task<CustomerDto> Create(CreateCustomerDto dto);
    Task<CustomerDto> Update(int id, CreateCustomerDto dto);
    Task Delete(int id);
}
