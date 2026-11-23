using System.ComponentModel.DataAnnotations;

namespace StayBnB.Models;

public class GuestCheckIn
{
    public int Id { get; set; }

    public int BookingId { get; set; }
    public Booking? Booking { get; set; }

    public int CheckinProcessId { get; set; }
    public CheckInProcess? CheckInProcess { get; set; }

    // checkin status - pending, completed, failed
    public string Status { get; set; } = "Pending"; 

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public List<GuestDocument> GuestDocuments { get; set; } = new();
}
