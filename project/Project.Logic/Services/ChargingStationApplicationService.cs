using Microsoft.EntityFrameworkCore;
using Project.DAL.Data;
using Project.DTO.ChargingStation;
using Project.DTO.Extensions;
using Project.DTO.Report;

namespace Project.Logic.Services
{
    public sealed class ChargingStationApplicationService
    {
        private readonly ApplicationDbContext _context;

        public ChargingStationApplicationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ChargingStationDto> CreateAsync(CreateChargingStationDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var station = dto.ToEntity();

            await _context.ChargingStations.AddAsync(station);
            await _context.SaveChangesAsync();

            return station.ToDto();
        }

        public async Task<ChargingStationDto?> GetByIdAsync(Guid stationId)
        {
            var station = await _context.ChargingStations
                .AsNoTracking()
                .FirstOrDefaultAsync(station => station.StationId == stationId);

            return station?.ToDto();
        }

        public async Task<List<ChargingStationDto>> GetAllAsync()
        {
            var stations = await _context.ChargingStations
                .AsNoTracking()
                .ToListAsync();

            return stations.Select(station => station.ToDto()).ToList();
        }

        public async Task<bool> UpdateAsync(UpdateChargingStationDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var station = await _context.ChargingStations
                .FirstOrDefaultAsync(station => station.StationId == dto.StationId);

            if (station == null)
                return false;

            station.UpdateFromDto(dto);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> SetOutOfServiceAsync(Guid stationId)
        {

            var station = await _context.ChargingStations
                .FirstOrDefaultAsync(station => station.StationId == stationId);

            if (station == null)
                return false;

            station.SetOutOfService();

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> SetAvailableAsync(Guid stationId)
        {

            var station = await _context.ChargingStations
                .FirstOrDefaultAsync(station => station.StationId == stationId);

            if (station == null)
                return false;

            station.SetAvailable();

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(Guid stationId)
        {

            var station = await _context.ChargingStations
                .FirstOrDefaultAsync(station => station.StationId == stationId);

            if (station == null)
                return false;

            bool hasSessions = await _context.ChargingSessions
                .AnyAsync(session => session.StationId == stationId);

            if (hasSessions)
                throw new InvalidOperationException(
                    "The station cannot be deleted because it has charging session history.");

            _context.ChargingStations.Remove(station);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<StationStatusGroupDto>> GetGroupedByStatusAsync()
        {
            var stations = await _context.ChargingStations
                .AsNoTracking()
                .ToListAsync();

            return stations
                .GroupBy(station => station.Status)
                .OrderBy(group => group.Key)
                .Select(group => new StationStatusGroupDto
                {
                    Status = group.Key.ToString(),
                    Stations = group.Select(station => station.ToDto()).ToList()
                })
                .ToList();
        }
    }
}
