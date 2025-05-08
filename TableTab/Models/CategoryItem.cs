namespace TableTab.Models
{
    public class CategoryItem
    {
        int id;
        string name;
        string imageUrl;
        public int Id { get; private set; } 
        public string Name { get; private set; }
        
        public CategoryItem(int id, string name)
        {
            Id= id;
            Name= name;
        }
    }
}
