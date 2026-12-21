using Project.DTO.Car;
using Project.DTO.Report;
using Project.Logic.Services;
using Project.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Project.DAL.Data;
using Project.Tests.Helpers;
using Xunit;

namespace Project.Tests.Services
{
    public class CarApplicationServiceTests
    {
        private readonly ApplicationDbContext _context = TestDatabase.CreateContext();
        private readonly CarApplicationService _service;

        public CarApplicationServiceTests()
        {
            _service = new CarApplicationService(_context);
        }

        private async Task<Guid> AddUserAsync()
        {
            var user = new User("John", "john@example.com", "hash", new Wallet());
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user.UserId;
        }

        [Fact]
        public async Task CreateAsync_ShouldReturnCarDto()
        {
            Guid ownerId = await AddUserAsync();

            CarDto result = await _service.CreateAsync(new CreateCarDto
            {
                OwnerId = ownerId,
                Brand = "Tesla",
                Model = "Model 3",
                BatteryCapacityKWh = 75
            });

            Assert.Equal(ownerId, result.OwnerId);
            Assert.Equal("Tesla", result.Brand);
            Assert.Equal("Model 3", result.Model);
            Assert.Equal(75m, result.BatteryCapacityKWh);
        }

        [Fact]
        public async Task CreateAsync_ShouldThrowWhenOwnerDoesNotExist()
        {
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.CreateAsync(new CreateCarDto
                {
                    OwnerId = Guid.NewGuid(),
                    Brand = "Tesla",
                    Model = "Model 3",
                    BatteryCapacityKWh = 75
                }));
        }

        [Fact]
        public async Task GetByOwnerIdAsync_ShouldReturnOnlyOwnersCars()
        {
            Guid ownerId = await AddUserAsync();
            Guid otherOwnerId = await AddUserAsync();

            await _service.CreateAsync(new CreateCarDto
            {
                OwnerId = ownerId, Brand = "Tesla", Model = "Model 3", BatteryCapacityKWh = 75
            });
            await _service.CreateAsync(new CreateCarDto
            {
                OwnerId = otherOwnerId, Brand = "BMW", Model = "i4", BatteryCapacityKWh = 80
            });

            List<CarDto> result = await _service.GetByOwnerIdAsync(ownerId);

            Assert.Single(result);
            Assert.Equal("Tesla", result[0].Brand);
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateCarAndSave()
        {
            Guid ownerId = await AddUserAsync();
            var created = await _service.CreateAsync(new CreateCarDto
            {
                OwnerId = ownerId, Brand = "Tesla", Model = "Model 3", BatteryCapacityKWh = 75
            });

            bool updated = await _service.UpdateAsync(new UpdateCarDto
            {
                CarId = created.CarId, Brand = "Tesla", Model = "Model Y", BatteryCapacityKWh = 82
            });

            var reloaded = await _service.GetByIdAsync(created.CarId);

            Assert.True(updated);
            Assert.NotNull(reloaded);
            Assert.Equal("Model Y", reloaded.Model);
        }

        [Fact]
        public async Task UpdateAsync_ShouldReturnFalseWhenCarDoesNotExist()
        {
            bool updated = await _service.UpdateAsync(new UpdateCarDto
            {
                CarId = Guid.NewGuid(), Brand = "Tesla", Model = "Model Y", BatteryCapacityKWh = 82
            });

            Assert.False(updated);
        }

        [Fact]
        public async Task DeleteAsync_ShouldDeleteExistingCar()
        {
            Guid ownerId = await AddUserAsync();
            var created = await _service.CreateAsync(new CreateCarDto
            {
                OwnerId = ownerId, Brand = "Tesla", Model = "Model 3", BatteryCapacityKWh = 75
            });

            Assert.True(await _service.DeleteAsync(created.CarId));
            Assert.Null(await _service.GetByIdAsync(created.CarId));
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnFalseWhenCarDoesNotExist()
        {
            Assert.False(await _service.DeleteAsync(Guid.NewGuid()));
        }

        [Fact]
        public async Task DeleteAsync_ShouldThrowWhenCarHasSessions()
        {
            Guid ownerId = await AddUserAsync();
            var created = await _service.CreateAsync(new CreateCarDto
            {
                OwnerId = ownerId, Brand = "Tesla", Model = "Model 3", BatteryCapacityKWh = 75
            });
            _context.ChargingSessions.Add(
                new ChargingSession(ownerId, created.CarId, Guid.NewGuid()));
            await _context.SaveChangesAsync();

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.DeleteAsync(created.CarId));
            Assert.Contains("charging session history", ex.Message);
            Assert.NotNull(await _service.GetByIdAsync(created.CarId));
        }

        [Fact]
        public async Task GetGroupedByOwnerAsync_ShouldGroupCarsByOwner()
        {
            Guid firstOwnerId = await AddUserAsync();
            Guid secondOwnerId = await AddUserAsync();

            await _service.CreateAsync(new CreateCarDto
            {
                OwnerId = firstOwnerId, Brand = "Tesla", Model = "Model 3", BatteryCapacityKWh = 75
            });
            await _service.CreateAsync(new CreateCarDto
            {
                OwnerId = firstOwnerId, Brand = "Nissan", Model = "Leaf", BatteryCapacityKWh = 40
            });
            await _service.CreateAsync(new CreateCarDto
            {
                OwnerId = secondOwnerId, Brand = "BMW", Model = "i4", BatteryCapacityKWh = 80
            });

            List<OwnerCarsGroupDto> result = await _service.GetGroupedByOwnerAsync();

            Assert.Equal(2, result.Count);
            Assert.Equal(2, result.Single(group => group.OwnerId == firstOwnerId).Cars.Count);
            Assert.Single(result.Single(group => group.OwnerId == secondOwnerId).Cars);
            Assert.All(result, group => Assert.Equal("John", group.OwnerName));
        }

        [Fact]
        public async Task GetGroupedByOwnerAsync_ShouldReturnEmptyListWhenThereAreNoCars()
        {
            List<OwnerCarsGroupDto> result = await _service.GetGroupedByOwnerAsync();

            Assert.Empty(result);
        }

        [Fact]
        public async Task DeactivateAsync_ShouldMarkCarInactiveAndActivateShouldRestoreIt()
        {
            Guid ownerId = await AddUserAsync();
            var created = await _service.CreateAsync(new CreateCarDto
            {
                OwnerId = ownerId, Brand = "Tesla", Model = "Model 3", BatteryCapacityKWh = 75
            });

            Assert.True(created.IsActive);

            Assert.True(await _service.DeactivateAsync(created.CarId));
            Assert.False((await _service.GetByIdAsync(created.CarId))!.IsActive);

            Assert.True(await _service.ActivateAsync(created.CarId));
            Assert.True((await _service.GetByIdAsync(created.CarId))!.IsActive);
        }

        [Fact]
        public async Task DeactivateAsync_ShouldReturnFalseForUnknownCar()
        {
            Assert.False(await _service.DeactivateAsync(Guid.NewGuid()));
            Assert.False(await _service.ActivateAsync(Guid.NewGuid()));
        }

        [Fact]
        public async Task DeactivateAsync_ShouldThrowWhenCarHasActiveSession()
        {
            Guid ownerId = await AddUserAsync();
            var created = await _service.CreateAsync(new CreateCarDto
            {
                OwnerId = ownerId, Brand = "Tesla", Model = "Model 3", BatteryCapacityKWh = 75
            });
            _context.ChargingSessions.Add(
                new ChargingSession(ownerId, created.CarId, Guid.NewGuid()));
            await _context.SaveChangesAsync();

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.DeactivateAsync(created.CarId));
            Assert.Contains("active charging session", ex.Message);
        }
    }
}
