using PatoRestuarant.Models;
using PatoRestuarant.Repositories.CategoryRepository;
using PatoRestuarant.Repositories.MenuRepositories;

namespace PatoRestuarant.Services.MenuServices
{
    public class MenuService : IMenuService
    {
        private readonly IMenuRepository _menuRepository;
        private readonly ICategoryRepository _categoryRepository;

        public MenuService(IMenuRepository menuRepository, ICategoryRepository categoryRepository)
        {
            _menuRepository = menuRepository;
            _categoryRepository = categoryRepository;
        }
        public IEnumerable<Category> GetCategiries()
        {
            return _categoryRepository.GetAll();
        }
        public IEnumerable<MenuItem> GetAllMenus()
        {
            return _menuRepository.GetAll();
        }
        public List<IGrouping<string, MenuItem>> GetAllForMenu()
        {
            return _menuRepository.GetAlMenu();
        }
        public MenuItem? GetMenu(int id)
        {
            return _menuRepository.GetById(id);
        }

        public void CreateMenu(MenuItem menuItem)
        {
            _menuRepository.Add(menuItem);
        }

        public void EditMenu(MenuItem menuItem)
        {
            _menuRepository.Update(menuItem);
        }

        public void RemoveMenu(int id)
        {
            var menu = _menuRepository.GetById(id);
            if (menu != null)
            {
                _menuRepository.Delete(menu);
            }
        }
    }
}
