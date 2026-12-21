using DAL;
using Microsoft.EntityFrameworkCore;
using Services.DTO;
using Services.Mapping;

namespace Services;

//   KeyNotFoundException      - the id does not exist
//   ArgumentException         - the data is invalid (empty name or email)
//   AlreadyExistsException    - another customer already has this email
//   InvalidOperationException - the data is fine but the operation is not allowed (still in use)
public class CustomerService(AppDbContext dbContext) : ICustomerService
{
    private AppDbContext Db { get; } = dbContext;

    public async Task<List<CustomerDto>> GetAll()
    {
        var customers = await Db.Customers.AsNoTracking().ToListAsync();
        return customers.Select(c => c.ToDto()).ToList();
    }

    public async Task<CustomerDto> GetById(int id)
    {
        var customer = await Db.Customers.FindAsync(id)
            ?? throw new KeyNotFoundException($"Customer {id} not found.");

        return customer.ToDto();
    }

    public async Task<CustomerDto> Create(CreateCustomerDto dto)
    {
        await ThrowIfInvalid(dto);

        var customer = dto.ToEntity();
        Db.Customers.Add(customer);
        await Db.SaveChangesAsync();
        return customer.ToDto();
    }

    public async Task<CustomerDto> Update(int id, CreateCustomerDto dto)
    {
        var customer = await Db.Customers.FindAsync(id)
            ?? throw new KeyNotFoundException($"Customer {id} not found.");
        await ThrowIfInvalid(dto, ignoreCustomerId: id);

        customer.FirstName = dto.FirstName;
        customer.LastName = dto.LastName;
        customer.Email = dto.Email;
        await Db.SaveChangesAsync();
        return customer.ToDto();
    }

    public async Task Delete(int id)
    {
        var customer = await Db.Customers.FindAsync(id)
            ?? throw new KeyNotFoundException($"Customer {id} not found.");

        if (await Db.Reservations.AnyAsync(r => r.CustomerId == id))
            throw new InvalidOperationException("Customer still has reservations.");

        if (await Db.Payments.AnyAsync(p => p.CustomerId == id))
            throw new InvalidOperationException("Customer still has payments.");

        Db.Customers.Remove(customer);
        await Db.SaveChangesAsync();
    }

    // Throws ArgumentException when the data is not valid, AlreadyExistsException when another customer has the same email.
    // ignoreCustomerId lets a customer be saved with their own, unchanged email.
    private async Task ThrowIfInvalid(CreateCustomerDto dto, int ignoreCustomerId = 0)
    {
        if (string.IsNullOrWhiteSpace(dto.FirstName) || string.IsNullOrWhiteSpace(dto.LastName))
            throw new ArgumentException("First name and last name are required.");

        if (string.IsNullOrWhiteSpace(dto.Email))
            throw new ArgumentException("Email is required.");

        var email = dto.Email.ToLower();
        if (await Db.Customers.AnyAsync(c => c.Email.ToLower() == email && c.Id != ignoreCustomerId))
            throw new AlreadyExistsException($"Customer with email {dto.Email} already exists.");
    }
}
