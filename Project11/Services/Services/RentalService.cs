using DAL;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Services.DTO.Rental;
using Microsoft.EntityFrameworkCore;
using Services.Mapping;
using Project1.Model;
using Model;

namespace Services.Services
{
    public class RentalService:IRentalService
    {
        private readonly AppDbContext _dbContext;
        public RentalService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<List<RentalDto>> GetAllAsync()
        {
            var rentals = await _dbContext.Rentals.ToListAsync();
            return rentals.Select(r => r.ToDto()).ToList();
        }
        public async Task<RentalDto?> GetByIdAsync(int id)
        {
            var rental = await _dbContext.Rentals.FindAsync(id);
            return rental?.ToDto();
        }
        public async Task<List<RentalDto>> GetActiveRentalsAsync()
        {
            var rentals = await _dbContext.Rentals.Where(r => r.Status == RentalStatus.Active).ToListAsync();
            return rentals.Select(r => r.ToDto()).ToList();
        }
        public async Task<List<RentalDto>> GetByCustomerIdAsync(int customerId)
        {
            var rentals = await _dbContext.Rentals.Where(r => r.CustomerId == customerId).ToListAsync();
            return rentals.Select(r => r.ToDto()).ToList();
        }
        public async Task<RentalDto> CreateAsync(CreateRentalDto dto)
        {
            var car = await _dbContext.Cars.FindAsync(dto.CarId);
            if (car == null) throw new Exception("Null");
            var customer = await _dbContext.Customers.FindAsync(dto.CustomerId);
            if (customer == null) throw new Exception("Null");

            car.Rent();

            var rental = dto.ToEntity();
            _dbContext.Rentals.Add(rental);
            await _dbContext.SaveChangesAsync();
            return rental.ToDto();
        }
        public async Task<RentalDto> CompleteAsync(int id, DateTime endDate)
        {
            var rental = await _dbContext.Rentals.Include(r => r.Car).FirstOrDefaultAsync(r => r.Id == id);
            if (rental == null || rental.Car == null) throw new Exception("Null");
            rental.Complete(endDate, rental.Car.PricePerHour);
            rental.Car.Return();
            await _dbContext.SaveChangesAsync();
            return rental.ToDto();
        }
        public async Task DeleteAsync(int id)
        {
            var rental = await _dbContext.Rentals.Include(r => r.Car).FirstOrDefaultAsync(r => r.Id == id);
            if (rental == null) throw new Exception("Null");
            if(rental.Status == RentalStatus.Active)
            {
                rental.Car?.Return();
            }
            _dbContext.Rentals.Remove(rental);
            await _dbContext.SaveChangesAsync();
        }
    }
}
