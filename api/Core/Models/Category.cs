using api.Core.Models;

namespace api.Core.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<BookCategories> BookCategories { get; set; } = new List<BookCategories>();
    }
}
