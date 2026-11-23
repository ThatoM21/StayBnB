using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace StayBnB.ViewModels
{
    public class HostApplicationViewModel
    {
        [Required, StringLength(100)]
        public string Title { get; set; } = "";

        [Required]
        public string Description { get; set; } = "";

        [Required]
        public string Address { get; set; } = "";

        [Range(0, 1000000)]
        public decimal PricePerNight { get; set; }

        [Required]
        public IFormFile? Image { get; set; }
    }
}
