using System.ComponentModel.DataAnnotations;

namespace StayBnB.Models;

public class CheckInProcess
{
    public int Id { get; set; }

    public int PropertyId { get; set; }
    public HostProperty? Property { get; set; }

    [Required, StringLength(200)]
    public string Title { get; set; } = "";

    public string StepsJson { get; set; } = "";

    public DateTime CreatedAt { get; set; } = DateTime.Now;

}
