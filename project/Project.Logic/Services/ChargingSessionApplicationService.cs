using Microsoft.EntityFrameworkCore;
using Project.DAL.Data;
using Project.DTO.ChargingSession;
using Project.DTO.Extensions;
using Project.DTO.Report;
using Project.Model.Entities;
using Project.Model.Enums;
using Project.Model.Interfaces;

namespace Project.Logic.Services
{
    public sealed class ChargingSessionApplicationService
    {
        private readonly ApplicationDbContext _context;
        private readonly IChargingSessionService _chargingSessionService = new ChargingSessionService();

        public ChargingSessionApplicationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ChargingSessionDto> StartSessionAsync(
            StartChargingSessionDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var user = await _context.Users
                .FirstOrDefaultAsync(user => user.UserId == dto.UserId);
            if (user == null)
                throw new InvalidOperationException("User not found.");

            var car = await _context.Cars
                .FirstOrDefaultAsync(car => car.CarId == dto.CarId);
            if (car == null)
                throw new InvalidOperationException("Car not found.");

            var station = await _context.ChargingStations
                .FirstOrDefaultAsync(station => station.StationId == dto.StationId);
            if (station == null)
                throw new InvalidOperationException("Charging station not found.");

            var session = _chargingSessionService.StartSession(
                user,
                car,
                station);

            if (session is not ChargingSession concreteSession)
                throw new InvalidOperationException("Unknown session implementation.");

            await _context.ChargingSessions.AddAsync(concreteSession);
            await _context.SaveChangesAsync();

            return concreteSession.ToDto();
        }

        public async Task<bool> FinishSessionAsync(
            FinishChargingSessionDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var user = await _context.Users
                .Include(user => user.Wallet)
                    .ThenInclude(wallet => wallet.Transactions)
                .FirstOrDefaultAsync(user => user.UserId == dto.UserId);
            if (user == null)
                throw new InvalidOperationException("User not found.");

            var session = await _context.ChargingSessions
                .FirstOrDefaultAsync(session => session.SessionId == dto.SessionId);
            if (session == null)
                throw new InvalidOperationException("Charging session not found.");

            var station = await _context.ChargingStations
                .FirstOrDefaultAsync(station => station.StationId == dto.StationId);
            if (station == null)
                throw new InvalidOperationException("Charging station not found.");

            bool successful = _chargingSessionService.FinishSession(
                user,
                session,
                station,
                dto.EnergyConsumedKWh,
                dto.PricePerKWh);

            if (!successful)
                return false;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task CancelSessionAsync(
            CancelChargingSessionDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var session = await _context.ChargingSessions
                .FirstOrDefaultAsync(session => session.SessionId == dto.SessionId);
            if (session == null)
                throw new InvalidOperationException("Charging session not found.");

            var station = await _context.ChargingStations
                .FirstOrDefaultAsync(station => station.StationId == dto.StationId);
            if (station == null)
                throw new InvalidOperationException("Charging station not found.");

            _chargingSessionService.CancelSession(session, station);

            await _context.SaveChangesAsync();
        }

        public async Task<ChargingSessionDto?> GetByIdAsync(Guid sessionId)
        {
            var session = await _context.ChargingSessions
                .AsNoTracking()
                .FirstOrDefaultAsync(session => session.SessionId == sessionId);

            return session?.ToDto();
        }

        public async Task<List<ChargingSessionDto>> GetAllAsync()
        {
            var sessions = await _context.ChargingSessions
                .AsNoTracking()
                .ToListAsync();

            return sessions.Select(session => session.ToDto()).ToList();
        }

        public async Task<List<ChargingSessionDto>> GetByUserIdAsync(Guid userId)
        {
            var sessions = await _context.ChargingSessions
                .AsNoTracking()
                .Where(session => session.UserId == userId)
                .ToListAsync();

            return sessions.Select(session => session.ToDto()).ToList();
        }

        public async Task<List<ChargingSessionDto>> GetByStationIdAsync(Guid stationId)
        {
            var sessions = await _context.ChargingSessions
                .AsNoTracking()
                .Where(session => session.StationId == stationId)
                .ToListAsync();

            return sessions.Select(session => session.ToDto()).ToList();
        }

        public async Task<List<StationSessionsSummaryDto>> GetSummaryByStationAsync()
        {
            var sessions = await _context.ChargingSessions
                .AsNoTracking()
                .ToListAsync();

            var stations = await _context.ChargingStations
                .AsNoTracking()
                .ToListAsync();

            var stationNames = stations.ToDictionary(
                station => station.StationId,
                station => station.Name);

            return sessions
                .GroupBy(session => session.StationId)
                .Select(group => new StationSessionsSummaryDto
                {
                    StationId = group.Key,
                    StationName = stationNames.TryGetValue(group.Key, out var name)
                        ? name
                        : "Unknown station",
                    TotalSessions = group.Count(),
                    CompletedSessions = group.Count(
                        session => session.Status == ChargingSessionStatus.Completed),
                    TotalEnergyKWh = group.Sum(session => session.EnergyConsumedKWh),
                    TotalRevenue = group.Sum(session => session.TotalCost)
                })
                .OrderByDescending(summary => summary.TotalRevenue)
                .ToList();
        }
    }
}
