namespace TableTab.Models
{
    public class Item
    {
        public int Id { get; set; }
        public Menu Menu { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public double Price { get; set; }
        public int? CategoryId { get; set; } // Should be int?
        public string? ImageUrl { get; set; }
        public bool Availability { get; set; } // Should be bool
        public double? Calories { get; set; }
        public double? Proteins { get; set; }
        public double? Carbohydrates { get; set; }
        public double? Fats { get; set; }
        public Dictionary<string, double?> Nutrients = new();
        public Dictionary<string, bool?> Allergens = new();
        public List<Ingredient> Ingredients { get; set; } = new List<Ingredient>();

        // Constructor expects int? for categoryId
        public Item(int id, Menu menu, string name, string? description, double price,
                    int? categoryId, string? imageUrl, bool availability, double? calories,
                    double? proteins, double? carbohydrates, double? fats, bool? milk, bool? eggs, bool? fish, bool? peanuts, bool? wheat, bool? soybeans, List<Ingredient> ingredients)
        {
            Id = id; Menu = menu; Name = name; Description = description; Price = price;
            CategoryId = categoryId; ImageUrl = imageUrl; Availability = availability; Calories = calories;
            Proteins = proteins; Carbohydrates = carbohydrates; Fats = fats; Ingredients = ingredients ?? new List<Ingredient>();
            Nutrients["Proteins"] = proteins;
            Nutrients["Carbohydrates"] = carbohydrates;
            Nutrients["Fats"] = fats;

            Allergens["Milk"] = milk;
            Allergens["Eggs"] = eggs;
            Allergens["Fish"] = fish;
            Allergens["Peanuts"] = peanuts;
            Allergens["Wheat"] = wheat;
            Allergens["Soybeans"] = soybeans;
        }
        

        /* public void ChangeAvailability(bool availability)
         { this.availability = availability; }

         public void ChangePrice(double price)
         { this.price = price; }

         public void ChangeImage(string imageurl)
         { this.imageurl = imageurl; }*/

    }
}
