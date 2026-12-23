using System.ComponentModel.DataAnnotations;

namespace PatoRestuarant.Models
{
    //M2
    public class Message
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter your name")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 50 characters")]
        public string SenderName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your email")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        public string SenderEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a subject")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Subject must be between 3 and 100 characters")]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please write your message")]
        [StringLength(1000, MinimumLength = 10, ErrorMessage = "Message must be at least 10 characters")]
        public string MessageBody { get; set; } = string.Empty;

        public DateTime SentAt { get; set; } = DateTime.Now;
        public bool IsRead { get; set; } = false;
        public bool IsReplied { get; set; } = false;

        public int? UserId { get; set; }
        public User? User { get; set; }
    }
}