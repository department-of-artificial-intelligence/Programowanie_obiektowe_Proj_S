using Services.DTO;

namespace Services;

// Payments are only added, never changed or removed.
public interface IPaymentService
{
    Task<List<PaymentDto>> GetAll();
    Task<PaymentDto> GetById(int id);
    Task<List<PaymentDto>> GetByCustomer(int customerId);
    Task<PaymentDto> Create(CreatePaymentDto dto);
}
