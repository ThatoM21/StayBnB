using System.ComponentModel.DataAnnotations;

namespace StayBnB.Models;

public class WishlistItem
{
    public int Id { get; set; }

    public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }

    public int PropertyId { get; set; }
    public HostProperty? Property { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
