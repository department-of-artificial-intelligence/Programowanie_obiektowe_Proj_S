namespace Model;

public class Reservation
{
    public int Id { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }

    public int ParkingSlotId { get; set; }
    public ParkingSlot ParkingSlot { get; set; } = null!;

    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
}
