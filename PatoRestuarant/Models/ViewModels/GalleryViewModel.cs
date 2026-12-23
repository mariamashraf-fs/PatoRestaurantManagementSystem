using PatoRestuarant.Models;
using System.Collections.Generic;

namespace PatoRestuarant.ViewModels
{
    public class GalleryViewModel
    {
        public List<MenuItem> MenuItems { get; set; } = new();
        public List<Blog> Blogs { get; set; } = new();
        public List<Event> Events { get; set; } = new();
    }
}