using DAL;
using Microsoft.EntityFrameworkCore;
using Services.DTO;
using Services.Mapping;

namespace Services;

// Errors are exceptions:
//   KeyNotFoundException - the payment id or the customer does not exist
//   ArgumentException    - the data is invalid (amount not above zero)
public class PaymentService(AppDbContext dbContext) : IPaymentService
{
    private AppDbContext Db { get; } = dbContext;

    public async Task<List<PaymentDto>> GetAll()
    {
        var payments = await Db.Payments.AsNoTracking().ToListAsync();
        return payments.Select(p => p.ToDto()).ToList();
    }

    public async Task<PaymentDto> GetById(int id)
    {
        var payment = await Db.Payments.FindAsync(id)
            ?? throw new KeyNotFoundException($"Payment {id} not found.");

        return payment.ToDto();
    }

    public async Task<List<PaymentDto>> GetByCustomer(int customerId)
    {
        var payments = await Db.Payments.Where(p => p.CustomerId == customerId).AsNoTracking().ToListAsync();
        return payments.Select(p => p.ToDto()).ToList();
    }

    public async Task<PaymentDto> Create(CreatePaymentDto dto)
    {
        await ThrowIfInvalid(dto);

        var payment = dto.ToEntity();
        payment.PaidAt = DateTime.Now;
        Db.Payments.Add(payment);
        await Db.SaveChangesAsync();
        return payment.ToDto();
    }

    // Throws ArgumentException when the data is not valid, KeyNotFoundException when the customer does not exist.
    private async Task ThrowIfInvalid(CreatePaymentDto dto)
    {
        if (dto.Amount <= 0)
            throw new ArgumentException("Amount must be greater than zero.");

        if (!await Db.Customers.AnyAsync(c => c.Id == dto.CustomerId))
            throw new KeyNotFoundException($"Customer {dto.CustomerId} not found.");
    }
}
