using System.ComponentModel.DataAnnotations;

namespace StayBnB.Models;

public class Notification
{
    public int Id { get; set; }

    public string UserId { get; set; } = "";

    [Required, StringLength(100)]
    public string Title { get; set; } = "";

    // this is the notification type
    public string Type { get; set; } = ""; 

    public DateTime CreatedAt { get; set; } = DateTime.Now;

}
