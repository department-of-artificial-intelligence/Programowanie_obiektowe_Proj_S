using Services.DTO.Rental;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface IRentalService
    {
        Task<List<RentalDto>> GetAllAsync();
        Task<RentalDto?> GetByIdAsync(int id);
        Task<List<RentalDto>> GetActiveRentalsAsync();
        Task<List<RentalDto>> GetByCustomerIdAsync(int customerId);
        Task<RentalDto> CreateAsync(CreateRentalDto dto);
        Task<RentalDto> CompleteAsync(int id, DateTime endDate);
        Task DeleteAsync(int id);
    }
}
