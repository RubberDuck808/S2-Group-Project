using Interfaces;
using TableTab.Models;

namespace TableTab.Services
{
    
    public class MenuService:IMenuService
    {
        
        public List<MenuItem> GetMenuItems()
        {
            return new List<MenuItem>
        {
            new MenuItem
            {
                Id = 1,
                Name = "Sushi Platter",
                Description = "Fresh sushi selection",
                Price = 12.99m,
                ImageUrl = "/images/sushi.jpg",
                Ingredients = new List<string> { "Rice", "Fish", "Seaweed" },
                Allergies = new List<string> { "Fish", "Gluten" },
                Nutrition = new List<string> { "Calories: 250", "Protein: 20g" }
            },
            new MenuItem
            {
                Id = 2,
                Name = "Spicy Ramen",
                Description = "Japanese ramen with spicy broth",
                Price = 9.49m,
                ImageUrl = "/images/ramen.png",
                Ingredients = new List<string> { "Noodles", "Pork", "Spices" },
                Allergies = new List<string> { "Gluten", "Soy" },
                Nutrition = new List<string> { "Calories: 500", "Carbs: 70g" }
            }
        };
        }
    }
}
