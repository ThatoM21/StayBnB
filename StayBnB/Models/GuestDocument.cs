using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata;

namespace StayBnB.Models;

public class GuestDocument
{
    public int Id { get; set; }

    public int GuestCheckinId { get; set; }
    public GuestCheckIn? GuestCheckin { get; set; }

    [Required, StringLength(100)]
    public string DocumentType { get; set; } = "";

    [Required, StringLength(200)]
    public string FileName { get; set; } = "";

    // document status - pending, approved, rejected
    public string Status { get; set; } = "Pending";
}