using System.ComponentModel.DataAnnotations;

namespace StayBnB.Models;

public class HostApplication
{
    public int Id { get; set; }

    public string ApplicationUserId { get; set; } = "";
    public ApplicationUser? ApplicationUser { get; set; }

    public int PropertyId { get; set; }
    public HostProperty? Property { get; set; }

    // application status
    public string Status { get; set; } = "Pending"; 

    public DateTime AppliedAt { get; set; } = DateTime.Now;
}
