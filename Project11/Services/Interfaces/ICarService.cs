using Services.DTO.Car;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface ICarService
    {
        Task<List<CarDto>> GetAllAsync();
        Task<CarDto?> GetByIdAsync(int id);
        Task<List<CarDto>> GetAvailableCarsAsync();
        Task<List<CarDto>> GetByBranchIdAsync(int branchId);
        Task<CarDto> CreateAsync(CreateCarDto dto);
        Task UpdateAsync(int id, UpdateCarDto dto);
        Task DeleteAsync(int id);
    }
}
