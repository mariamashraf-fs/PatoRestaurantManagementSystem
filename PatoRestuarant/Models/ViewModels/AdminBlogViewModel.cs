namespace PatoRestuarant.Models.ViewModels
{
    public class AdminBlogViewModel
    {
        public List<Blog> Blogs { get; set; } = new List<Blog>();
        public int TotalBlogs { get; set; }
        public int PublishedBlogs { get; set; }
        public int UnpublishedBlogs { get; set; }
    }
}
