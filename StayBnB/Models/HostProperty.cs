using Microsoft.AspNetCore.Mvc.ViewEngines;
using System.ComponentModel.DataAnnotations;


namespace StayBnB.Models;

public class HostProperty
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; } = "";

    [Required]
    public string Description { get; set; } = "";

    [Range(0, 1000000)]
    public decimal PricePerNight { get; set; }

    public string HostId { get; set; } = "";
    public ApplicationUser? Host { get; set; }

    [Required]
    public string Address { get; set; } = "";

    public List<Booking> Bookings { get; set; } = new();
    public List<Review> Reviews { get; set; } = new();
    public List<PropertyImage> PropertyImages { get; set; } = new();
    public CheckInProcess? CheckInProcess { get; set; }
}
