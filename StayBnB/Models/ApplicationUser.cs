using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace StayBnB.Models;

public class ApplicationUser : IdentityUser
{
    [StringLength(50)]
    public string FirstName { get; set; } = "";

    [Required, StringLength(50)]
    public string LastName { get; set; } = "";

    public string ProfilePictureUrl { get; set; } = "";

    public DateTime CreatedAt { get; set; } = DateTime.Now;

}
