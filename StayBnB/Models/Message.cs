using System.ComponentModel.DataAnnotations;

namespace StayBnB.Models;

public class Message
{
    public int Id { get; set; }

    public string SenderId { get; set; } = "";

    public string ReceiverId { get; set; } = "";

    [Required]
    public string Content { get; set; } = "";

    public DateTime Timestamp { get; set; } = DateTime.Now;
}
