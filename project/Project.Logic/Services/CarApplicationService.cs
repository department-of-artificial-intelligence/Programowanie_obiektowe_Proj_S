using Microsoft.EntityFrameworkCore;
using Project.DAL.Data;
using Project.DTO.Car;
using Project.DTO.Extensions;
using Project.DTO.Report;
using Project.Model.Enums;

namespace Project.Logic.Services
{
    public sealed class CarApplicationService
    {
        private readonly ApplicationDbContext _context;

        public CarApplicationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<CarDto> CreateAsync(CreateCarDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);


            var owner = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(user => user.UserId == dto.OwnerId);

            if (owner == null)
                throw new InvalidOperationException("Car owner not found.");

            if (!owner.IsActive)
                throw new InvalidOperationException("Cars cannot be added to an inactive user.");

            var car = dto.ToEntity();

            await _context.Cars.AddAsync(car);
            await _context.SaveChangesAsync();

            return car.ToDto();
        }

        public async Task<CarDto?> GetByIdAsync(Guid carId)
        {
            var car = await _context.Cars
                .AsNoTracking()
                .FirstOrDefaultAsync(car => car.CarId == carId);

            return car?.ToDto();
        }

        public async Task<List<CarDto>> GetAllAsync()
        {
            var cars = await _context.Cars
                .AsNoTracking()
                .ToListAsync();

            return cars.Select(car => car.ToDto()).ToList();
        }

        public async Task<List<CarDto>> GetByOwnerIdAsync(Guid ownerId)
        {
            var cars = await _context.Cars
                .AsNoTracking()
                .Where(car => car.OwnerId == ownerId)
                .ToListAsync();

            return cars.Select(car => car.ToDto()).ToList();
        }

        public async Task<bool> UpdateAsync(UpdateCarDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var car = await _context.Cars
                .FirstOrDefaultAsync(car => car.CarId == dto.CarId);

            if (car == null)
                return false;

            car.UpdateFromDto(dto);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(Guid carId)
        {

            var car = await _context.Cars
                .FirstOrDefaultAsync(car => car.CarId == carId);

            if (car == null)
                return false;

            bool hasSessions = await _context.ChargingSessions
                .AnyAsync(session => session.CarId == carId);

            if (hasSessions)
                throw new InvalidOperationException(
                    "The car cannot be deleted because it has charging session history. Deactivate it instead.");

            _context.Cars.Remove(car);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeactivateAsync(Guid carId)
        {
            var car = await _context.Cars
                .FirstOrDefaultAsync(car => car.CarId == carId);

            if (car == null)
                return false;

            bool hasActiveSession = await _context.ChargingSessions
                .AnyAsync(session => session.CarId == carId
                    && session.Status == ChargingSessionStatus.Active);

            if (hasActiveSession)
                throw new InvalidOperationException(
                    "The car cannot be deactivated while it has an active charging session.");

            car.Deactivate();
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ActivateAsync(Guid carId)
        {
            var car = await _context.Cars
                .FirstOrDefaultAsync(car => car.CarId == carId);

            if (car == null)
                return false;

            car.Activate();
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<OwnerCarsGroupDto>> GetGroupedByOwnerAsync()
        {
            var cars = await _context.Cars
                .AsNoTracking()
                .ToListAsync();

            var users = await _context.Users
                .AsNoTracking()
                .ToListAsync();

            var ownerNames = users.ToDictionary(user => user.UserId, user => user.Name);

            return cars
                .GroupBy(car => car.OwnerId)
                .Select(group => new OwnerCarsGroupDto
                {
                    OwnerId = group.Key,
                    OwnerName = ownerNames.TryGetValue(group.Key, out var name)
                        ? name
                        : "Unknown owner",
                    Cars = group.Select(car => car.ToDto()).ToList()
                })
                .OrderBy(group => group.OwnerName)
                .ToList();
        }
    }
}
