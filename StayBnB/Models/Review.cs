using System.ComponentModel.DataAnnotations;

namespace StayBnB.Models;

public class Review
{
    public int Id { get; set; }

    public int PropertyId { get; set; }
    public HostProperty? Property { get; set; }

    public string ReviewerId { get; set; } = "";
    public ApplicationUser? Reviewer { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; }

    [StringLength(3000)]
    public string Comment { get; set; } = "";

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
