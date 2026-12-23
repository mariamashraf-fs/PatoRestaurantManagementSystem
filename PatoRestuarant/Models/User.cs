
using Microsoft.AspNetCore.Identity;
namespace PatoRestuarant.Models

{
    public class User: IdentityUser<int>
    {
        //public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        //public string Email { get; set; } = string.Empty;
        //public string PasswordHash { get; set; } = string.Empty;
        //public string PhoneNumber { get; set; } = string.Empty;
        public string Role { get; set; } = "Customer";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Message>? Messages { get; set; } = new List<Message>();

    }
}
