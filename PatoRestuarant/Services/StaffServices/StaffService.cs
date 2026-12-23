using PatoRestuarant.Models;
using PatoRestuarant.Repositories.StaffRepositories;

namespace PatoRestuarant.Services.StaffServices
{
    public class StaffService : IStaffService
    {
        private readonly IStaffRepository _staffRepository;

        public StaffService(IStaffRepository staffRepository)
        {
            _staffRepository = staffRepository;
        }

        public IEnumerable<Employee> GetAllStaff(string? search, string? shift)
        {
            var query = _staffRepository.GetAll().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                string s = search.Trim().ToLower();
                query = query.Where(e => e.FullName.ToLower().Contains(s) ||
                                         e.JobTitle.ToLower().Contains(s));
            }

            if (!string.IsNullOrWhiteSpace(shift) && shift != "All")
            {
                query = query.Where(e => e.Shift == shift);
            }

            return query.OrderBy(e => e.FullName).ToList();
        }

        public IEnumerable<Employee> GetAllStaff()
        {
            var query = _staffRepository.GetAll();
            return query.OrderBy(e => e.FullName).ToList();
        }

        public Employee? GetStaff(int id) => _staffRepository.GetById(id);

        public void CreateStaff(Employee employee) => _staffRepository.Add(employee);

        public void EditStaff(Employee employee) => _staffRepository.Update(employee);

        public void ToggleStatus(int id)
        {
            var emp = _staffRepository.GetById(id);
            if (emp != null)
            {
                emp.IsActive = !emp.IsActive;
                _staffRepository.Update(emp);
            }
        }

        public void RemoveStaff(int id)
        {
            var emp = _staffRepository.GetById(id);
            if (emp != null)
            {
                _staffRepository.Delete(emp);
            }
        }
    }
}
