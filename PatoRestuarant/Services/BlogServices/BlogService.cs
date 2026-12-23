using PatoRestuarant.Models;
using PatoRestuarant.Repositories.BlogRepository;

namespace PatoRestuarant.Services.BlogServices
{
    public class BlogService : IBlogService
    {
        private readonly IBlogRepository _blogRepository;

        public BlogService(IBlogRepository blogRepository)
        {
            _blogRepository = blogRepository;
        }

        public IEnumerable<Blog> GetAllBlogs() => _blogRepository.GetAll();
        public Blog? GetBlog(int id) => _blogRepository.GetById(id);

        public void CreateBlog(Blog blog) => _blogRepository.Add(blog);
        public void EditBlog(Blog blog) => _blogRepository.Update(blog);

        public void ToggleStatus(int id)
        {
            var blog = _blogRepository.GetById(id);
            if (blog != null)
            {
                blog.IsPublished = !blog.IsPublished;
                _blogRepository.Update(blog);
            }
        }

        public void RemoveBlog(int id)
        {
            var blog = _blogRepository.GetById(id);
            if (blog != null)
            {
                _blogRepository.Delete(blog);
            }
        }
    }
}
