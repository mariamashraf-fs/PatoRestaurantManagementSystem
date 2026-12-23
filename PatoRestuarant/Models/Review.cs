using System.ComponentModel.DataAnnotations;

namespace PatoRestuarant.Models
{
    //M2
    public class Review
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter your name")]
        [MinLength(3, ErrorMessage = "Name must be at least 3 characters")]
        public string CustomerName { get; set; } = null!;

        [Required(ErrorMessage = "Please select a rating")]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
        public int Rating { get; set; }

        [Required(ErrorMessage = "Please write your review")]
        [MinLength(10, ErrorMessage = "Review must be at least 10 characters")]
        public string Comment { get; set; } = null!;

        public DateTime ReviewDate { get; set; }
        public bool IsApproved { get; set; }
        public int? UserId { get; set; }
        public User? User { get; set; }
    }
}