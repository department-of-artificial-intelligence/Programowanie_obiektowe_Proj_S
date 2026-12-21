using Model.Enums;

namespace Model;

public class ParkingSlot
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public SlotFlags Flags { get; set; }

    public int ParkingLotId { get; set; }
    public ParkingLot ParkingLot { get; set; } = null!;

    public List<Reservation> Reservations { get; set; } = [];
}
