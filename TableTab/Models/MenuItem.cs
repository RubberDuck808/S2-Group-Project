namespace TableTab.Models
{
    public class MenuItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } 


        public List<string> Ingredients { get; set; } = new List<string>();
        public List<string> Allergies { get; set; } = new List<string>();
        public List<string> Nutrition { get; set; } = new List<string>();
    }
}
