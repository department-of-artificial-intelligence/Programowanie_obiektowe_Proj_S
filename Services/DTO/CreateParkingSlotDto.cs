using Model.Enums;

namespace Services.DTO;

public class CreateParkingSlotDto
{
    public int ParkingLotId { get; set; }
    public string Number { get; set; } = string.Empty;
    public SlotFlags Flags { get; set; }
}
