using System.ComponentModel.DataAnnotations;

namespace StayBnB.Models;

public class PropertyImage
{
    public int Id { get; set; }

    public int PropertyId { get; set; }
    public HostProperty? Property { get; set; }

    [Required]
    public string ImageUrl { get; set; } = "";
}
