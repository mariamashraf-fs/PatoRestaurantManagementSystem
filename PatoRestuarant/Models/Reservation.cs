using System.ComponentModel.DataAnnotations;

namespace PatoRestuarant.Models
{
    public class Reservation
    {

        public int Id { get; set; }
        [Required(ErrorMessage = "Customer name is required")]
        public string CustomerName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Phone number is required")]
        public string CustomerPhone { get; set; } = string.Empty;
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string? CustomerEmail { get; set; }
        [Required(ErrorMessage = "Reservation date is required")]
        public DateTime ReservationDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Reservation date is required")]
        public TimeSpan StartTime { get; set; } = TimeSpan.Zero;
        public TimeSpan EndTime { get; set; } = TimeSpan.Zero;
        [Required(ErrorMessage = "Number of guests is required")]
        [Range(1, 20, ErrorMessage = "Guest count must be between 1 and 20")]
        public int GuestCount { get; set; }

        public ReservationStatus Status { get; set; } = ReservationStatus.Pending;
        public string? SpecialNotes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int? UserId { get; set; }
        public User? User { get; set; }

        public int? TableId { get; set; }
        public Table? Table { get; set; }
    }
}
