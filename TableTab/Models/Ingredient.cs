namespace TableTab.Models
{
    public class Ingredient
    {
        int id;
        Restaurant restaurant;
        string name;
        double quantity;

        public Ingredient()
        {

        }
        public Ingredient(int id, Restaurant restuarant, string name, double quantity)
        {
            this.id = id;
            this.restaurant = restuarant;
            this.name = name;
            this.quantity = quantity;
        }
    }
}
