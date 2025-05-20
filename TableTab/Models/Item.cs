using System.Collections.Generic;
using System.Text.Json.Serialization; // For JsonConstructor if needed

namespace TableTab.Models
{
    public class Item
    {
        public int Id { get; set; }
        public Menu Menu { get; set; } // Changed back to Menu object
        // public int? MenuId { get; set; } // This would be used if you update DBHelper.cs

        public string Name { get; set; }
        public string? Description { get; set; }
        public double Price { get; set; }
        public int? CategoryId { get; set; }
        public string? ImageUrl { get; set; }
        public bool Availability { get; set; }
        public double? Calories { get; set; }

        public Dictionary<string, double?> Nutrients { get; set; }
        public Dictionary<string, bool?> Allergens { get; set; }
        public List<Ingredient> Ingredients { get; set; } // Ensure Ingredient is serializable

        // Parameterless constructor
        public Item()
        {
            Name = string.Empty;
            Ingredients = new List<Ingredient>();
            Nutrients = new Dictionary<string, double?>();
            Allergens = new Dictionary<string, bool?>();
            Availability = true;
            // Menu = new Menu(); // Or null. Ensure Menu has a parameterless constructor if initialized here.
            // And ensure Menu class itself is serializable.
        }

        // Constructor used in BasketModel.cs (Id, Name, Price)
        public Item(int itemId, string itemName, double itemPrice) : this()
        {
            Id = itemId;
            Name = itemName;
            Price = itemPrice;
            // If Menu is essential even for this constructor, it would need to be passed or set.
            // For now, assuming Menu might be null or set later for items created this way.
        }

        // Full constructor - reverted to take a Menu object as the second argument
        public Item(int id, Menu menu, string name, string? description, double price,
                    int? categoryId, string? imageUrl, bool availability, double? calories,
                    double? proteins, double? carbohydrates, double? fats, bool? milk, bool? eggs, bool? fish, bool? peanuts, bool? wheat, bool? soybeans, List<Ingredient>? ingredients) : this()
        {
            Id = id;
            Menu = menu; // Now expects a Menu object
            Name = name;
            Description = description;
            Price = price;
            CategoryId = categoryId;
            ImageUrl = imageUrl;
            Availability = availability;
            Calories = calories;

            // Collections are initialized by the parameterless constructor due to ": this()"
            // So, no need for "?? new Dictionary..." here if chaining is maintained.

            Nutrients["Proteins"] = proteins;
            Nutrients["Carbohydrates"] = carbohydrates;
            Nutrients["Fats"] = fats;
            if (calories.HasValue) Nutrients["Calories"] = calories;


            Allergens["Milk"] = milk;
            Allergens["Eggs"] = eggs;
            Allergens["Fish"] = fish;
            Allergens["Peanuts"] = peanuts;
            Allergens["Wheat"] = wheat;
            Allergens["Soybeans"] = soybeans;
        }
    }
}