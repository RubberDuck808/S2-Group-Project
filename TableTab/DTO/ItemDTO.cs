// DTO/ItemDTO.cs
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DTO
{
    public class ItemDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Menu ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Menu ID.")]
        public int MenuId { get; set; } // Need to know which menu it belongs to

        [Required(ErrorMessage = "Item name is required.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Price is required.")]
        [Range(0.01, 10000.00, ErrorMessage = "Price must be between $0.01 and $10,000.")]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; } // Use decimal for currency

        // Store Category as string for simplicity in DTO/Form, map later if needed
        public string? CategoryName { get; set; }
        public int? CategoryId { get; set; } // Can hold Category ID if you have one

        [DataType(DataType.ImageUrl)]
        public string? ImageUrl { get; set; } // Store URL after upload

        public bool Availability { get; set; } = true;

        // --- Nutrition (Use decimal? in DTO for flexibility) ---
        [Range(0, 10000, ErrorMessage = "Calories value is out of range.")]
        public decimal? Calories { get; set; }
        [Range(0, 1000, ErrorMessage = "Proteins value is out of range.")]
        public decimal? Proteins { get; set; }
        [Range(0, 1000, ErrorMessage = "Carbohydrates value is out of range.")]
        public decimal? Carbohydrates { get; set; }
        [Range(0, 1000, ErrorMessage = "Fats value is out of range.")]
        public decimal? Fats { get; set; }

        // --- Allergens (Booleans for easier form binding) ---
        public bool HasMilk { get; set; }
        public bool HasEggs { get; set; }
        public bool HasFish { get; set; }
        public bool HasPeanuts { get; set; }
        public bool HasWheat { get; set; }
        public bool HasSoybeans { get; set; }

        // --- Dictionaries for client consumption via SignalR ---
        // These will be populated before sending the DTO over SignalR
        public Dictionary<string, bool> AllergensForClient { get; set; } = new Dictionary<string, bool>();
        public Dictionary<string, string> NutrientsForClient { get; set; } = new Dictionary<string, string>(); // Send as strings for simple display

        // Helper method to populate dictionaries for client consumption
        public void PopulateClientDictionaries()
        {
            AllergensForClient["Milk"] = HasMilk;
            AllergensForClient["Eggs"] = HasEggs;
            AllergensForClient["Fish"] = HasFish;
            AllergensForClient["Peanuts"] = HasPeanuts;
            AllergensForClient["Wheat"] = HasWheat;
            AllergensForClient["Soybeans"] = HasSoybeans;

            // Format nutrients as strings for client display
            if (Calories.HasValue) NutrientsForClient["Calories"] = Calories.Value.ToString("N0");
            if (Proteins.HasValue) NutrientsForClient["Protein"] = Proteins.Value.ToString("N1") + "g";
            if (Carbohydrates.HasValue) NutrientsForClient["Carbs"] = Carbohydrates.Value.ToString("N1") + "g";
            if (Fats.HasValue) NutrientsForClient["Fat"] = Fats.Value.ToString("N1") + "g";
        }
    }
}