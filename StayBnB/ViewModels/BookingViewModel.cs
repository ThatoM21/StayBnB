using System.ComponentModel.DataAnnotations;

namespace StayBnB.ViewModels
{
    public class BookingViewModel
    {
        public int PropertyId { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime CheckIn { get; set; } = DateTime.Today.AddDays(1);

        [Required, DataType(DataType.Date)]
        public DateTime CheckOut { get; set; } = DateTime.Today.AddDays(2);
    }
}
