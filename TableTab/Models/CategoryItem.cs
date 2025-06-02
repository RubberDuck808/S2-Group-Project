using System.ComponentModel.DataAnnotations;

namespace TableTab.Models
{
    public class CategoryItem
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "Category name is required.")]
        public string? Name { get; set; }

        public string? Path { get; set; }

        public CategoryItem(int? id, string? name)
        {
            Id = id;
            Name = name;
        }

        public CategoryItem(int? id, string? name, string? path)
        {
            Id = id;
            Name = name;
            Path = path;
        }

        public CategoryItem()
        {

        }
    }
}
