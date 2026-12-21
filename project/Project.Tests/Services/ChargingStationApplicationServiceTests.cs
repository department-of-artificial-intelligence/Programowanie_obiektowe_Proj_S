using Project.DTO.ChargingStation;
using Project.DTO.Report;
using Project.Logic.Services;
using Project.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Project.DAL.Data;
using Project.Tests.Helpers;
using Xunit;

namespace Project.Tests.Services
{
    public class ChargingStationApplicationServiceTests
    {
        private readonly ApplicationDbContext _context = TestDatabase.CreateContext();
        private readonly ChargingStationApplicationService _service;

        public ChargingStationApplicationServiceTests()
        {
            _service = new ChargingStationApplicationService(_context);
        }

        private Task<ChargingStationDto> CreateStationAsync() =>
            _service.CreateAsync(new CreateChargingStationDto
            {
                Name = "Station 1",
                Address = "Warsaw, Poland",
                PowerKW = 150
            });

        [Fact]
        public async Task CreateAsync_ShouldReturnAvailableStationDto()
        {
            ChargingStationDto result = await CreateStationAsync();

            Assert.NotEqual(Guid.Empty, result.StationId);
            Assert.Equal("Station 1", result.Name);
            Assert.Equal("Available", result.Status);
            Assert.NotNull(await _service.GetByIdAsync(result.StationId));
        }

        [Fact]
        public async Task CreateAsync_ShouldThrowForInvalidPower()
        {
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
                _service.CreateAsync(new CreateChargingStationDto
                {
                    Name = "Station 1",
                    Address = "Warsaw, Poland",
                    PowerKW = 0
                }));
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllStations()
        {
            await CreateStationAsync();
            await CreateStationAsync();

            Assert.Equal(2, (await _service.GetAllAsync()).Count);
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateStationAndSave()
        {
            var created = await CreateStationAsync();

            bool updated = await _service.UpdateAsync(new UpdateChargingStationDto
            {
                StationId = created.StationId,
                Name = "Station 2",
                Address = "Krakow, Poland",
                PowerKW = 200
            });

            var reloaded = await _service.GetByIdAsync(created.StationId);

            Assert.True(updated);
            Assert.NotNull(reloaded);
            Assert.Equal("Station 2", reloaded.Name);
            Assert.Equal(200m, reloaded.PowerKW);
        }

        [Fact]
        public async Task UpdateAsync_ShouldReturnFalseForUnknownStation()
        {
            bool updated = await _service.UpdateAsync(new UpdateChargingStationDto
            {
                StationId = Guid.NewGuid(),
                Name = "Station 2",
                Address = "Krakow, Poland",
                PowerKW = 200
            });

            Assert.False(updated);
        }

        [Fact]
        public async Task SetOutOfServiceAndSetAvailable_ShouldChangeStatus()
        {
            var created = await CreateStationAsync();

            Assert.True(await _service.SetOutOfServiceAsync(created.StationId));
            Assert.Equal("OutOfService", (await _service.GetByIdAsync(created.StationId))!.Status);

            Assert.True(await _service.SetAvailableAsync(created.StationId));
            Assert.Equal("Available", (await _service.GetByIdAsync(created.StationId))!.Status);
        }

        [Fact]
        public async Task SetOutOfServiceAndSetAvailable_ShouldReturnFalseForUnknownStation()
        {
            Assert.False(await _service.SetOutOfServiceAsync(Guid.NewGuid()));
            Assert.False(await _service.SetAvailableAsync(Guid.NewGuid()));
        }

        [Fact]
        public async Task DeleteAsync_ShouldDeleteExistingStation()
        {
            var created = await CreateStationAsync();

            Assert.True(await _service.DeleteAsync(created.StationId));
            Assert.Null(await _service.GetByIdAsync(created.StationId));
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnFalseForUnknownStation()
        {
            Assert.False(await _service.DeleteAsync(Guid.NewGuid()));
        }

        [Fact]
        public async Task DeleteAsync_ShouldThrowWhenStationHasSessions()
        {
            var created = await CreateStationAsync();
            _context.ChargingSessions.Add(
                new ChargingSession(Guid.NewGuid(), Guid.NewGuid(), created.StationId));
            await _context.SaveChangesAsync();

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.DeleteAsync(created.StationId));
            Assert.Contains("charging session history", ex.Message);
            Assert.NotNull(await _service.GetByIdAsync(created.StationId));
        }

        [Fact]
        public async Task GetGroupedByStatusAsync_ShouldGroupStationsByStatus()
        {
            await CreateStationAsync();
            await CreateStationAsync();
            var outOfService = await CreateStationAsync();
            await _service.SetOutOfServiceAsync(outOfService.StationId);

            List<StationStatusGroupDto> result = await _service.GetGroupedByStatusAsync();

            Assert.Equal(2, result.Count);
            Assert.Equal("Available", result[0].Status);
            Assert.Equal(2, result[0].Stations.Count);
            Assert.Equal("OutOfService", result[1].Status);
            Assert.Single(result[1].Stations);
        }

        [Fact]
        public async Task GetGroupedByStatusAsync_ShouldReturnEmptyListWhenThereAreNoStations()
        {
            List<StationStatusGroupDto> result = await _service.GetGroupedByStatusAsync();

            Assert.Empty(result);
        }
    }
}
