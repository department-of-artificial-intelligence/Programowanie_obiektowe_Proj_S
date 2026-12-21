using DAL;
using Microsoft.EntityFrameworkCore;
using Services.DTO;
using Services.Extensions;
using Services.Mapping;

namespace Services;

// Errors are exceptions:
//   KeyNotFoundException      - the id does not exist
//   ArgumentException         - the data is invalid (empty number, end before start)
//   AlreadyExistsException    - the parking lot already has a slot with this number
//   InvalidOperationException - the data is fine but the operation is not allowed (still in use)
public class ParkingSlotService(AppDbContext dbContext) : IParkingSlotService
{
    private AppDbContext Db { get; } = dbContext;

    public async Task<List<ParkingSlotDto>> GetAll()
    {
        var slots = await Db.ParkingSlots.AsNoTracking().ToListAsync();
        return slots.Select(s => s.ToDto()).ToList();
    }

    public async Task<ParkingSlotDto> GetById(int id)
    {
        var slot = await Db.ParkingSlots.FindAsync(id)
            ?? throw new KeyNotFoundException($"Parking slot {id} not found.");

        return slot.ToDto();
    }

    public async Task<List<ParkingSlotDto>> GetByLot(int parkingLotId)
    {
        var slots = await Db.ParkingSlots.Where(s => s.ParkingLotId == parkingLotId).AsNoTracking().ToListAsync();
        return slots.Select(s => s.ToDto()).ToList();
    }

    // Slots without any reservation overlapping [start, end), optionally only in one parking lot.
    public async Task<List<ParkingSlotDto>> GetFree(DateTime start, DateTime end, int? parkingLotId = null)
    {
        if (end <= start)
            throw new ArgumentException("End must be after start.");

        var busySlotIds = await Db.Reservations
            .Overlapping(start, end)
            .Select(r => r.ParkingSlotId)
            .ToListAsync();

        var slots = await Db.ParkingSlots
            .Where(s => !busySlotIds.Contains(s.Id))
            .Where(s => parkingLotId == null || s.ParkingLotId == parkingLotId)
            .AsNoTracking()
            .ToListAsync();

        return slots.Select(s => s.ToDto()).ToList();
    }

    public async Task<ParkingSlotDto> Create(CreateParkingSlotDto dto)
    {
        await ThrowIfInvalid(dto);

        var slot = dto.ToEntity();
        Db.ParkingSlots.Add(slot);
        await Db.SaveChangesAsync();
        return slot.ToDto();
    }

    public async Task<ParkingSlotDto> Update(int id, CreateParkingSlotDto dto)
    {
        var slot = await Db.ParkingSlots.FindAsync(id)
            ?? throw new KeyNotFoundException($"Parking slot {id} not found.");
        await ThrowIfInvalid(dto, ignoreSlotId: id);

        slot.ParkingLotId = dto.ParkingLotId;
        slot.Number = dto.Number;
        slot.Flags = dto.Flags;
        await Db.SaveChangesAsync();
        return slot.ToDto();
    }

    public async Task Delete(int id)
    {
        var slot = await Db.ParkingSlots.FindAsync(id)
            ?? throw new KeyNotFoundException($"Parking slot {id} not found.");

        if (await Db.Reservations.AnyAsync(r => r.ParkingSlotId == id))
            throw new InvalidOperationException("Parking slot still has reservations.");

        Db.ParkingSlots.Remove(slot);
        await Db.SaveChangesAsync();
    }

    // Throws ArgumentException when the data is not valid, KeyNotFoundException when the parking lot does not exist,
    // AlreadyExistsException when the lot already has a slot with this number.
    // ignoreSlotId lets a slot be saved with its own, unchanged number.
    private async Task ThrowIfInvalid(CreateParkingSlotDto dto, int ignoreSlotId = 0)
    {
        if (string.IsNullOrWhiteSpace(dto.Number))
            throw new ArgumentException("Number is required.");

        if (!await Db.ParkingLots.AnyAsync(l => l.Id == dto.ParkingLotId))
            throw new KeyNotFoundException($"Parking lot {dto.ParkingLotId} not found.");

        var number = dto.Number.ToLower();
        if (await Db.ParkingSlots.AnyAsync(s => s.ParkingLotId == dto.ParkingLotId && s.Number.ToLower() == number && s.Id != ignoreSlotId))
            throw new AlreadyExistsException($"Parking slot {dto.Number} already exists in this parking lot.");
    }
}
