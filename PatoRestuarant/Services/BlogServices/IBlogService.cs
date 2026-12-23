using PatoRestuarant.Models;

namespace PatoRestuarant.Services.BlogServices
{
    public interface IBlogService
    {
        IEnumerable<Blog> GetAllBlogs();
        Blog? GetBlog(int id);
        void CreateBlog(Blog blog);
        void EditBlog(Blog blog);
        void ToggleStatus(int id);
        void RemoveBlog(int id);
    }
}
