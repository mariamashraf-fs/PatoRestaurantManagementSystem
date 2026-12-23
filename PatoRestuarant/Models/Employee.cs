namespace PatoRestuarant.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public decimal Salary { get; set; }
        public DateTime HireDate { get; set; } = DateTime.Now;
        public string Shift { get; set; } = "Morning";
        public bool IsActive { get; set; } = true;

    }
}
