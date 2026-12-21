namespace Services.DTO;

public class CreateReservationDto
{
    public int ParkingSlotId { get; set; }
    public int CustomerId { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
}
