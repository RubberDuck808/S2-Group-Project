using System.Data;

namespace TableTab.Models
{
    public class Menu
    {
        public int Id { get; set; }
        public Restaurant Restaurant { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public List<Item> Items { get; set; } = new List<Item>();

        public Menu(int id, Restaurant restaurant, string name, string? description)
        {
            Id = id; Restaurant = restaurant; Name = name; Description = description; Items = new List<Item>();
        }

        public Menu(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public void ChangeName(string name)
        { this.Name = name; }

        public void ChangeDescription(string description)
        { this.Description = description; }

    }
}
