using Model;
using Services.DTO;

namespace Services.Mapping;

public static class ReservationMapping
{
    public static ReservationDto ToDto(this Reservation reservation) =>
        new()
        {
            Id = reservation.Id,
            ParkingSlotId = reservation.ParkingSlotId,
            CustomerId = reservation.CustomerId,
            Start = reservation.Start,
            End = reservation.End,
        };

    public static Reservation ToEntity(this CreateReservationDto dto) =>
        new() { ParkingSlotId = dto.ParkingSlotId, CustomerId = dto.CustomerId, Start = dto.Start, End = dto.End };
}
