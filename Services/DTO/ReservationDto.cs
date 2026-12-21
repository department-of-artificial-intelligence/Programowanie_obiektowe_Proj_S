namespace Services.DTO;

public class ReservationDto
{
    public int Id { get; set; }
    public int ParkingSlotId { get; set; }
    public int CustomerId { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
}
