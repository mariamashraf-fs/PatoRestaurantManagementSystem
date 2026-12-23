using PatoRestuarant.Models;

namespace PatoRestuarant.Repositories.StaffRepositories
{
    public interface IStaffRepository
    {
        IEnumerable<Employee> GetAll();
        Employee? GetById(int id);
        void Add(Employee employee);
        void Update(Employee employee);
        void Delete(Employee employee);
    }
}
