using PatoRestuarant.Models;

namespace PatoRestuarant.Services.StaffServices
{
    public interface IStaffService
    {
        IEnumerable<Employee> GetAllStaff(string? search, string? shift);
        Employee? GetStaff(int id);
        IEnumerable<Employee> GetAllStaff();
        void CreateStaff(Employee employee);
        void EditStaff(Employee employee);
        void ToggleStatus(int id);
        void RemoveStaff(int id);
    }
}
