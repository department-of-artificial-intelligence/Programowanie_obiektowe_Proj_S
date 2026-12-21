using Project.DTO.ChargingSession;
using Project.DTO.Report;
using Project.Logic.Services;
using Project.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Project.DAL.Data;
using Project.Tests.Helpers;
using Xunit;

namespace Project.Tests.Services
{
    public class ChargingSessionApplicationServiceTests
    {
        private readonly ApplicationDbContext _context = TestDatabase.CreateContext();
        private readonly ChargingSessionApplicationService _service;

        public ChargingSessionApplicationServiceTests()
        {
            _service = new ChargingSessionApplicationService(_context);
        }

        private sealed record Scenario(User User, Car Car, ChargingStation Station);

        private async Task<Scenario> CreateScenarioAsync(decimal balance = 100m)
        {
            var user = new User("John", "john@example.com", "hash", new Wallet());
            if (balance > 0)
                user.Wallet.Deposit(balance);

            var car = new Car(user.UserId, "Tesla", "Model 3", 75);
            var station = new ChargingStation("Station 1", "Warsaw, Poland", 150);

            _context.Users.Add(user);
            _context.Cars.Add(car);
            _context.ChargingStations.Add(station);
            await _context.SaveChangesAsync();

            return new Scenario(user, car, station);
        }

        private async Task<string> ReloadStationStatusAsync(Guid stationId)
        {
            var station = await _context.ChargingStations
                .AsNoTracking()
                .FirstAsync(station => station.StationId == stationId);

            return station.Status.ToString();
        }

        private async Task<decimal> ReloadBalanceAsync(Guid userId)
        {
            var user = await _context.Users
                .Include(user => user.Wallet)
                .AsNoTracking()
                .FirstAsync(user => user.UserId == userId);

            return user.Wallet.Balance;
        }

        private static StartChargingSessionDto StartDto(Scenario s) => new()
        {
            UserId = s.User.UserId,
            CarId = s.Car.CarId,
            StationId = s.Station.StationId
        };

        [Fact]
        public async Task StartSessionAsync_ShouldReturnActiveSessionDtoAndOccupyStation()
        {
            var s = await CreateScenarioAsync();

            ChargingSessionDto result = await _service.StartSessionAsync(StartDto(s));

            Assert.Equal("Active", result.Status);
            Assert.Equal(s.User.UserId, result.UserId);
            Assert.Equal(s.Car.CarId, result.CarId);
            Assert.Equal(s.Station.StationId, result.StationId);
            Assert.Equal("InUse", await ReloadStationStatusAsync(s.Station.StationId));
            Assert.NotNull(await _service.GetByIdAsync(result.SessionId));
        }

        [Fact]
        public async Task StartSessionAsync_ShouldThrowWhenEntitiesAreMissing()
        {
            var s = await CreateScenarioAsync();

            var noUser = StartDto(s);
            noUser.UserId = Guid.NewGuid();
            var noCar = StartDto(s);
            noCar.CarId = Guid.NewGuid();
            var noStation = StartDto(s);
            noStation.StationId = Guid.NewGuid();

            await Assert.ThrowsAsync<InvalidOperationException>(() => _service.StartSessionAsync(noUser));
            await Assert.ThrowsAsync<InvalidOperationException>(() => _service.StartSessionAsync(noCar));
            await Assert.ThrowsAsync<InvalidOperationException>(() => _service.StartSessionAsync(noStation));
        }

        [Fact]
        public async Task StartSessionAsync_ShouldThrowWhenStationIsAlreadyInUse()
        {
            var s = await CreateScenarioAsync();
            await _service.StartSessionAsync(StartDto(s));

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.StartSessionAsync(StartDto(s)));
        }

        [Fact]
        public async Task FinishSessionAsync_ShouldCompleteSessionPayAndSave()
        {
            var s = await CreateScenarioAsync(100m);
            var started = await _service.StartSessionAsync(StartDto(s));

            bool finished = await _service.FinishSessionAsync(new FinishChargingSessionDto
            {
                UserId = s.User.UserId,
                SessionId = started.SessionId,
                StationId = s.Station.StationId,
                EnergyConsumedKWh = 20m,
                PricePerKWh = 2m
            });

            var dto = await _service.GetByIdAsync(started.SessionId);

            Assert.True(finished);
            Assert.NotNull(dto);
            Assert.Equal("Completed", dto.Status);
            Assert.Equal(40m, dto.TotalCost);
            Assert.Equal(60m, await ReloadBalanceAsync(s.User.UserId));
            Assert.Equal("Available", await ReloadStationStatusAsync(s.Station.StationId));
        }

        [Fact]
        public async Task FinishSessionAsync_ShouldReturnFalseWhenBalanceIsInsufficient()
        {
            var s = await CreateScenarioAsync(10m);
            var started = await _service.StartSessionAsync(StartDto(s));

            bool finished = await _service.FinishSessionAsync(new FinishChargingSessionDto
            {
                UserId = s.User.UserId,
                SessionId = started.SessionId,
                StationId = s.Station.StationId,
                EnergyConsumedKWh = 20m,
                PricePerKWh = 2m
            });

            var dto = await _service.GetByIdAsync(started.SessionId);

            Assert.False(finished);
            Assert.NotNull(dto);
            Assert.Equal("Active", dto.Status);
            Assert.Equal(10m, await ReloadBalanceAsync(s.User.UserId));
        }

        [Fact]
        public async Task FinishSessionAsync_ShouldThrowWhenSessionDoesNotExist()
        {
            var s = await CreateScenarioAsync();

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.FinishSessionAsync(new FinishChargingSessionDto
                {
                    UserId = s.User.UserId,
                    SessionId = Guid.NewGuid(),
                    StationId = s.Station.StationId,
                    EnergyConsumedKWh = 20m,
                    PricePerKWh = 2m
                }));
        }

        [Fact]
        public async Task CancelSessionAsync_ShouldCancelSessionAndReleaseStation()
        {
            var s = await CreateScenarioAsync(100m);
            var started = await _service.StartSessionAsync(StartDto(s));

            await _service.CancelSessionAsync(new CancelChargingSessionDto
            {
                SessionId = started.SessionId,
                StationId = s.Station.StationId
            });

            var dto = await _service.GetByIdAsync(started.SessionId);

            Assert.NotNull(dto);
            Assert.Equal("Cancelled", dto.Status);
            Assert.Equal("Available", await ReloadStationStatusAsync(s.Station.StationId));
            Assert.Equal(100m, await ReloadBalanceAsync(s.User.UserId));
        }

        [Fact]
        public async Task CancelSessionAsync_ShouldThrowWhenSessionDoesNotExist()
        {
            var s = await CreateScenarioAsync();

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.CancelSessionAsync(new CancelChargingSessionDto
                {
                    SessionId = Guid.NewGuid(),
                    StationId = s.Station.StationId
                }));
        }

        [Fact]
        public async Task GetByUserIdAndStationId_ShouldFilterSessions()
        {
            var s = await CreateScenarioAsync();
            var started = await _service.StartSessionAsync(StartDto(s));

            var byUser = await _service.GetByUserIdAsync(s.User.UserId);
            var byStation = await _service.GetByStationIdAsync(s.Station.StationId);
            var byOtherUser = await _service.GetByUserIdAsync(Guid.NewGuid());
            var all = await _service.GetAllAsync();

            Assert.Single(byUser);
            Assert.Equal(started.SessionId, byUser[0].SessionId);
            Assert.Single(byStation);
            Assert.Empty(byOtherUser);
            Assert.Single(all);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNullWhenSessionDoesNotExist()
        {
            Assert.Null(await _service.GetByIdAsync(Guid.NewGuid()));
        }

        [Fact]
        public async Task GetSummaryByStationAsync_ShouldGroupSessionsByStation()
        {
            var s = await CreateScenarioAsync(100m);

            var first = await _service.StartSessionAsync(StartDto(s));
            await _service.FinishSessionAsync(new FinishChargingSessionDto
            {
                UserId = s.User.UserId,
                SessionId = first.SessionId,
                StationId = s.Station.StationId,
                EnergyConsumedKWh = 20m,
                PricePerKWh = 2m
            });

            var second = await _service.StartSessionAsync(StartDto(s));
            await _service.CancelSessionAsync(new CancelChargingSessionDto
            {
                SessionId = second.SessionId,
                StationId = s.Station.StationId
            });

            List<StationSessionsSummaryDto> result = await _service.GetSummaryByStationAsync();

            var summary = Assert.Single(result);
            Assert.Equal(s.Station.StationId, summary.StationId);
            Assert.Equal("Station 1", summary.StationName);
            Assert.Equal(2, summary.TotalSessions);
            Assert.Equal(1, summary.CompletedSessions);
            Assert.Equal(20m, summary.TotalEnergyKWh);
            Assert.Equal(40m, summary.TotalRevenue);
        }

        [Fact]
        public async Task GetSummaryByStationAsync_ShouldReturnEmptyListWhenThereAreNoSessions()
        {
            List<StationSessionsSummaryDto> result = await _service.GetSummaryByStationAsync();

            Assert.Empty(result);
        }
    }
}
