namespace TableTab.Models
{
    public class Ingredient
    {
        public int Id { get; set; }
        public Restaurant Restaurant { get; set; }
        public string Name { get; set; }
        public double Quantity { get; set; }

        public Ingredient(int id, Restaurant restaurant, string name, double quantity)
        {
            Id = id; Restaurant = restaurant; Name = name; Quantity = quantity;
        }
        public Ingredient()
        {
        }
    }
}
