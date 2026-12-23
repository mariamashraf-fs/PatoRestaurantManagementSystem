namespace PatoRestuarant.Models
{
    public class Event
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string? ImageUrl { get; set; }
        public decimal? PricePerPerson { get; set; }
        public int? MaxAttendees { get; set; }
        public bool IsActive { get; set; } = true;
    }
}