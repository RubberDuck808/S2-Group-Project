using Models.MenuItem_Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TableTab.ViewModels // Or your preferred ViewModels namespace
{
    public class AddMenuItemViewModel
    {
        [Required(ErrorMessage = "Please select a menu.")]
        public int MenuId { get; set; }

        public string Name { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        public decimal Price { get; set; }

        [Display(Name = "Category")] 
        public int? CategoryId { get; set; } // Or 'int CategoryId' if required

        [Required]
        public bool Availability { get; set; } = true;

        [Range(0, 10000)]
        public double? Calories { get; set; }

        [Range(0, 5000)]
        public double? Carbohydrates { get; set; }

        [Range(0, 5000)]
        public double? Proteins { get; set; }

        [Range(0, 5000)]
        public double? Fats { get; set; }

        public List<string>? Allergies { get; set; } = new List<string>();
        public List<ItemIngredientInputModel> ItemIngredients { get; set; } = new List<ItemIngredientInputModel>();
    }

}
