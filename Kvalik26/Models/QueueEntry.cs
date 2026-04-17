namespace Kvalik26.Models;

public class QueueEntry
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public int QueueNumber { get; set; }

    public Booking? Booking { get; set; }
}
