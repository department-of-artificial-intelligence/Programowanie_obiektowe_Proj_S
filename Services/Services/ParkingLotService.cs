using DAL;
using Microsoft.EntityFrameworkCore;
using Services.DTO;
using Services.Mapping;

namespace Services;

// Errors are exceptions:
//   KeyNotFoundException      - the id does not exist
//   ArgumentException         - the data is invalid (empty name)
//   AlreadyExistsException    - another parking lot already has this name
//   InvalidOperationException - the data is fine but the operation is not allowed (still in use)
public class ParkingLotService(AppDbContext dbContext) : IParkingLotService
{
    private AppDbContext Db { get; } = dbContext;

    public async Task<List<ParkingLotDto>> GetAll()
    {
        var lots = await Db.ParkingLots.AsNoTracking().ToListAsync();
        return lots.Select(l => l.ToDto()).ToList();
    }

    public async Task<ParkingLotDto> GetById(int id)
    {
        var lot = await Db.ParkingLots.FindAsync(id)
            ?? throw new KeyNotFoundException($"Parking lot {id} not found.");

        return lot.ToDto();
    }

    public async Task<ParkingLotDto> Create(CreateParkingLotDto dto)
    {
        await ThrowIfInvalid(dto);

        var lot = dto.ToEntity();
        Db.ParkingLots.Add(lot);
        await Db.SaveChangesAsync();
        return lot.ToDto();
    }

    public async Task<ParkingLotDto> Update(int id, CreateParkingLotDto dto)
    {
        var lot = await Db.ParkingLots.FindAsync(id)
            ?? throw new KeyNotFoundException($"Parking lot {id} not found.");
        await ThrowIfInvalid(dto, ignoreLotId: id);

        lot.Name = dto.Name;
        lot.Address = dto.Address;
        await Db.SaveChangesAsync();
        return lot.ToDto();
    }

    public async Task Delete(int id)
    {
        var lot = await Db.ParkingLots.FindAsync(id)
            ?? throw new KeyNotFoundException($"Parking lot {id} not found.");

        if (await Db.ParkingSlots.AnyAsync(s => s.ParkingLotId == id))
            throw new InvalidOperationException("Parking lot still has parking slots.");

        Db.ParkingLots.Remove(lot);
        await Db.SaveChangesAsync();
    }

    // Throws ArgumentException when the data is not valid, AlreadyExistsException when another lot has the same name.
    // ignoreLotId lets a lot be saved with its own, unchanged name.
    private async Task ThrowIfInvalid(CreateParkingLotDto dto, int ignoreLotId = 0)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("Name is required.");

        var name = dto.Name.ToLower();
        if (await Db.ParkingLots.AnyAsync(l => l.Name.ToLower() == name && l.Id != ignoreLotId))
            throw new AlreadyExistsException($"Parking lot \"{dto.Name}\" already exists.");
    }
}
