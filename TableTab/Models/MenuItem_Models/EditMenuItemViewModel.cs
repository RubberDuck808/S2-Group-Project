using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.MenuItem_Models
{
    public class EditMenuItemViewModel
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "Please select a menu.")]
        public int MenuId { get; set; }

        [Required]
        [StringLength(150)]
        public string? Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [Range(0.01, 10000)]
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Price { get; set; }

        [Display(Name = "Category")] // Optional: For a nicer label if not using asp-for's default
        public int? CategoryId { get; set; } // Or 'int CategoryId' if required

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

        public List<string> Allergies { get; set; } = new List<string>();
        // Boolean flags match DB for easier mapping in Edit
        public bool Milk { get; set; }
        public bool Eggs { get; set; }
        public bool Fish { get; set; }
        public bool Peanuts { get; set; }
        public bool Wheat { get; set; }
        public bool Soybeans { get; set; }
    }
}
