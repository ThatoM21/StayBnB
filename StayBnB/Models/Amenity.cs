using System.ComponentModel.DataAnnotations;

namespace StayBnB.Models
{
    public class Amenity
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; } = "";

        [StringLength(50)]
        public string IconClass { get; set; } = "";
    }
}
