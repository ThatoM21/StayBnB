using System.ComponentModel.DataAnnotations;

namespace StayBnB.Models;

public class Booking
{
    public int Id { get; set; }

    public int PropertyId { get; set; }
    public HostProperty? Property { get; set; }

    public string GuestId { get; set; } = "";
    public ApplicationUser? Guest { get; set; }

    public DateTime CheckInDate { get; set; }

    public DateTime CheckOutDate { get; set; }

    public decimal TotalPrice { get; set; }

    // this maps to the booking status, which can be Pending, Confirmed, Cancelled
    public string Status { get; set; } = "Pending"; 

    public Payment? Payment { get; set; }
    public GuestCheckIn? GuestCheckin { get; set; }

}
