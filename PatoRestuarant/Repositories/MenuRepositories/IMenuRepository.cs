using PatoRestuarant.Models;

namespace PatoRestuarant.Repositories.MenuRepositories
{
    public interface IMenuRepository
    {
        IEnumerable<MenuItem> GetAll();
        MenuItem? GetById(int id);
        public List<IGrouping<string, MenuItem>> GetAlMenu();
        void Add(MenuItem menuItem);
        void Update(MenuItem menuItem);
        void Delete(MenuItem menuItem);
    }
}
