using System.ComponentModel.DataAnnotations;

namespace PatoRestuarant.Models.ViewModels
{
    public class EditReservationViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please select a reservation date.")]
        [DataType(DataType.Date)]
        public DateTime ReservationDate { get; set; }

        [Required(ErrorMessage = "Please select a start time.")]
        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }

        [Required(ErrorMessage = "Please specify the number of guests.")]
        [Range(1, 20, ErrorMessage = "Guest count must be between 1 and 20.")]
        public int GuestCount { get; set; }
    }
}
