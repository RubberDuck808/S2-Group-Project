using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TableTab.Models;

namespace Models.MenuItem_Models
{
    public class EditMenuItemViewModel
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "Please select a menu.")]
        public int MenuId { get; set; }
        public List<Menu> Menus{ get; set; } = new List<Menu>();

        [Required]
        [StringLength(150)]
        public string? Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        public string? Image { get; set; } 

        [Required]
        [Range(0.01, 10000)]
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Price { get; set; }

        [Display(Name = "Category")] // Optional: For a nicer label if not using asp-for's default
        public int CategoryId { get; set; }
        public List<CategoryItem> Categories { get; set; } = new List<CategoryItem>();

        [Required]
        public bool Availability { get; set; }

        [Range(0, 10000)]
        public double? Calories { get; set; }

        [Range(0, 5000)]
        public double? Carbohydrates { get; set; }

        [Range(0, 5000)]
        public double? Proteins { get; set; }

        [Range(0, 5000)]
        public double? Fats { get; set; }

        public Dictionary<string, bool> Allergies { get; set; } = new();

        // Boolean flags match DB for easier mapping in Edit
        public bool Milk { get; set; } = false;
        public bool Eggs { get; set; } = false;
        public bool Fish { get; set; } = false;
        public bool Peanuts { get; set; } = false;
        public bool Wheat { get; set; } = false;
        public bool Soybeans { get; set; } = false;

        public List<ItemIngredientInputModel> ItemIngredients { get; set; } = new List<ItemIngredientInputModel>();

        public List<ItemIngredientInputModel> AssociatedIngredients { get; set; } = new List<ItemIngredientInputModel>();

        public void AddAll()
        {
            Allergies.Clear();

            // Use lowercase keys to match your form naming convention
            Allergies["milk"] = Milk;
            Allergies["eggs"] = Eggs;
            Allergies["fish"] = Fish;
            Allergies["peanuts"] = Peanuts;
            Allergies["wheat"] = Wheat;
            Allergies["soybeans"] = Soybeans;
        }

        
        public void UpdateAllergenBooleansFromDictionary()
        {
            Milk = Allergies.GetValueOrDefault("milk", false);
            Eggs = Allergies.GetValueOrDefault("eggs", false);
            Fish = Allergies.GetValueOrDefault("fish", false);
            Peanuts = Allergies.GetValueOrDefault("peanuts", false);
            Wheat = Allergies.GetValueOrDefault("wheat", false);
            Soybeans = Allergies.GetValueOrDefault("soybeans", false);
            
        }

        [Required(ErrorMessage = "Please select a ingredients.")]
        public List<Ingredient> Ingredients { get; set; } = new List<Ingredient>();
    }
}
