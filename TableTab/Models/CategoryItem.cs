namespace TableTab.Models
{
    public class CategoryItem
    {
        public int? Id { get; private set; }
        public string? Name { get; private set; }

        public CategoryItem(int? id, string? name)
        {
            Id = id;
            Name = name;
        }
    }
}
