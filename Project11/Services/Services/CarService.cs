using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Services.DTO.Car;
using DAL;
using Microsoft.EntityFrameworkCore;
using Services.Mapping;
using Project1.Model;

namespace Services.Services
{
    public class CarService:ICarService
    {
        private readonly AppDbContext _dbContext;
        public CarService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<CarDto>> GetAllAsync()
        {
            var cars = await _dbContext.Cars.ToListAsync();
            return cars.Select(c => c.ToDto()).ToList();
        }
        public async Task<CarDto?> GetByIdAsync(int id)
        {
            var car = await _dbContext.Cars.FindAsync(id);
            return car?.ToDto();
        }
        public async Task<List<CarDto>> GetAvailableCarsAsync()
        {
            var cars = await _dbContext.Cars.Where(c => c.Status == CarStatus.Available).ToListAsync();
            return cars.Select(c => c.ToDto()).ToList();
        }
        public async Task<List<CarDto>> GetByBranchIdAsync(int branchId)
        {
            var cars = await _dbContext.Cars.Where(c => c.BranchId == branchId).ToListAsync();
            return cars.Select(c => c.ToDto()).ToList();
        }
        public async Task<CarDto> CreateAsync(CreateCarDto dto)
        {
            var car = dto.ToEntity();
            _dbContext.Cars.Add(car);
            await _dbContext.SaveChangesAsync();
            return car?.ToDto();
        }
        public async Task UpdateAsync(int id, UpdateCarDto dto)
        {
            var car = await _dbContext.Cars.FindAsync(id);
            if (car == null) throw new Exception("Null");
            car.UpdateEntity(dto);
            await _dbContext.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var car = await _dbContext.Cars.FindAsync(id);
            if (car == null) throw new Exception("Null");
            _dbContext.Cars.Remove(car);
            await _dbContext.SaveChangesAsync();
        }
    }
}
