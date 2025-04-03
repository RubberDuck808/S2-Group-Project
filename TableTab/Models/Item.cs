namespace TableTab.Models
{
    public class Item
    {
        public int id { get; private set; }
        Menu menu;
        public string name { get; private set; }
        string description;
        double price;
        string category;
        string imageurl;
        bool availability;
        double calories;
        double protein;
        double carbohydrates;
        double fats;
        List<Ingredient> ingredients;
        Status status;

        public Item (int id, Menu menu, string name, string desc, double price, string category, string imageurl, bool availability,
            double calories, double protein, double carbohydrates, double fats, List<Ingredient> ingredients)
        {
            this.id = id;
            this.menu = menu;
            this.name = name;
            this.description = desc;
            this.price = price;
            this.category = category;
            this.imageurl = imageurl;
            this.availability = availability;
            this.calories = calories;
            this.protein = protein;
            this.carbohydrates = carbohydrates;
            this.fats = fats;
            this.ingredients = ingredients;
            this.status = status;
        }

        public void ChangeAvailability(bool availability)
        { this.availability = availability; }

        public void ChangePrice(double price)
        { this.price = price; }

        public void ChangeImage(string imageurl)
        { this.imageurl = imageurl; }
    }
}
