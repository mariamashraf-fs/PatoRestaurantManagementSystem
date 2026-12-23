using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using PatoRestuarant.Models;

namespace PatoRestuarant.ViewModels
{
    public class UserProfileViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Full Name is required.")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Invalid phone number.")]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public IEnumerable<Reservation> CurrentReservations { get; set; } = new List<Reservation>();
        public IEnumerable<Reservation> ReservationHistory { get; set; } = new List<Reservation>();
        public IEnumerable<Review> MyReviews { get; set; } = new List<Review>();
        public IEnumerable<Message> MyMessages { get; set; } = new List<Message>();
    }
}