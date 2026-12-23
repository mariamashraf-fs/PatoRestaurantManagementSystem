using PatoRestuarant.Models;
using PatoRestuarant.Repositories.CategoryRepository;

namespace PatoRestuarant.Services.CategoryServices
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public IEnumerable<Category> GetAllCategories()
        {
            return _categoryRepository.GetAll();
        }

        public Category? GetCategory(int id)
        {
            return _categoryRepository.GetById(id);
        }

        public void CreateCategory(Category category)
        {
            _categoryRepository.Add(category);
        }

        public void EditCategory(Category category)
        {
            _categoryRepository.Update(category);
        }

        public void RemoveCategory(int id)
        {
            var category = _categoryRepository.GetById(id);
            if (category != null)
            {
                _categoryRepository.Delete(category);
            }
        }
    }
}