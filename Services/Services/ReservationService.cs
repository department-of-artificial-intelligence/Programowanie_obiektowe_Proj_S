using DAL;
using Microsoft.EntityFrameworkCore;
using Services.DTO;
using Services.Extensions;
using Services.Mapping;

namespace Services;

// Errors are exceptions:
//   KeyNotFoundException      - the id does not exist
//   ArgumentException         - the data is invalid (end not after start)
//   InvalidOperationException - the data is fine but the operation is not allowed (slot already reserved)
public class ReservationService(AppDbContext dbContext) : IReservationService
{
    private AppDbContext Db { get; } = dbContext;

    public async Task<List<ReservationDto>> GetAll()
    {
        var reservations = await Db.Reservations.AsNoTracking().ToListAsync();
        return reservations.Select(r => r.ToDto()).ToList();
    }

    public async Task<ReservationDto> GetById(int id)
    {
        var reservation = await Db.Reservations.FindAsync(id)
            ?? throw new KeyNotFoundException($"Reservation {id} not found.");

        return reservation.ToDto();
    }

    public async Task<List<ReservationDto>> GetByCustomer(int customerId)
    {
        var reservations = await Db.Reservations.Where(r => r.CustomerId == customerId).AsNoTracking().ToListAsync();
        return reservations.Select(r => r.ToDto()).ToList();
    }

    public async Task<ReservationDto> Create(CreateReservationDto dto)
    {
        await ThrowIfInvalid(dto);

        var reservation = dto.ToEntity();
        Db.Reservations.Add(reservation);
        await Db.SaveChangesAsync();
        return reservation.ToDto();
    }

    public async Task<ReservationDto> Update(int id, CreateReservationDto dto)
    {
        var reservation = await Db.Reservations.FindAsync(id)
            ?? throw new KeyNotFoundException($"Reservation {id} not found.");
        await ThrowIfInvalid(dto, ignoreReservationId: id);

        reservation.ParkingSlotId = dto.ParkingSlotId;
        reservation.CustomerId = dto.CustomerId;
        reservation.Start = dto.Start;
        reservation.End = dto.End;
        await Db.SaveChangesAsync();
        return reservation.ToDto();
    }

    public async Task Delete(int id)
    {
        var reservation = await Db.Reservations.FindAsync(id)
            ?? throw new KeyNotFoundException($"Reservation {id} not found.");

        Db.Reservations.Remove(reservation);
        await Db.SaveChangesAsync();
    }

    // Throws when the reservation cannot be saved: ArgumentException (end not after start),
    // KeyNotFoundException (slot or customer does not exist), InvalidOperationException (slot already reserved).
    // ignoreReservationId lets a reservation be changed without clashing with its own old time range.
    private async Task ThrowIfInvalid(CreateReservationDto dto, int ignoreReservationId = 0)
    {
        if (dto.End <= dto.Start)
            throw new ArgumentException("End must be after start.");

        if (!await Db.ParkingSlots.AnyAsync(s => s.Id == dto.ParkingSlotId))
            throw new KeyNotFoundException($"Parking slot {dto.ParkingSlotId} not found.");

        if (!await Db.Customers.AnyAsync(c => c.Id == dto.CustomerId))
            throw new KeyNotFoundException($"Customer {dto.CustomerId} not found.");

        var taken = await Db.Reservations
            .Overlapping(dto.Start, dto.End)
            .AnyAsync(r => r.ParkingSlotId == dto.ParkingSlotId && r.Id != ignoreReservationId);

        if (taken)
            throw new InvalidOperationException("Parking slot is already reserved in this time range.");
    }
}
