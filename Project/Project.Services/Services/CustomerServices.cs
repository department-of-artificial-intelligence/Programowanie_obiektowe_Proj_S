using Mapster;
using Project.DAL;
using Project.Model;
using Project.Model.DataModels;
using Project.Services.DTOs;
using Project.Services.Interfaces;

namespace Project.Services.Services;

public class CustomerService(ApplicationDbContext dbContext)
    : ICustomerService
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task AddCustomer(CreateCustomerDto customer)
    {
        ArgumentNullException.ThrowIfNull(customer);

        var mappedCustomer = customer.Adapt<Customer>();
        _dbContext.Customers.Add(mappedCustomer);

        await _dbContext.SaveChangesAsync();
    }
}