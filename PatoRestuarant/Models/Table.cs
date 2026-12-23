namespace PatoRestuarant.Models
{
    public class Table
    {
        public int Id { get; set; }
        public string TableNumber { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public string LocationArea { get; set; } = "Indoor";
        public bool IsActive { get; set; } = true;

        public ICollection<Reservation>? Reservations { get; set; } = new List<Reservation>();
    }
}
