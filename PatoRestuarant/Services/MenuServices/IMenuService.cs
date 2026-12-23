using PatoRestuarant.Models;

namespace PatoRestuarant.Services.MenuServices
{
    public interface IMenuService
    {
        IEnumerable<MenuItem> GetAllMenus();
        IEnumerable<Category> GetCategiries();
        public List<IGrouping<string, MenuItem>> GetAllForMenu();
        MenuItem? GetMenu(int id);
        void CreateMenu(MenuItem menuItem);
        void EditMenu(MenuItem menuItem);
        void RemoveMenu(int id);

    }
}
