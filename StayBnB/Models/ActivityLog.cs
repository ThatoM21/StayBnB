using System.ComponentModel.DataAnnotations;

namespace StayBnB.Models
{
    public class ActivityLog
    {
        public int Id { get; set; }

        public string UserId { get; set; } = "";

        [Required, StringLength(100)]
        public string Action { get; set; } = "";

        public string ActivityType { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
