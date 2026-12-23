using PatoRestuarant.Models;

namespace PatoRestuarant.Services.CategoryServices
{
    public interface ICategoryService
    {
        IEnumerable<Category> GetAllCategories();
        Category? GetCategory(int id);
        void CreateCategory(Category category);
        void EditCategory(Category category);
        void RemoveCategory(int id);
    }
}
