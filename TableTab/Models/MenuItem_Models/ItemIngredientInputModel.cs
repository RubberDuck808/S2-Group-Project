using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.MenuItem_Models;
public class ItemIngredientInputModel
{
    [Required]
    public int IngredientId { get; set; }

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Quantity must be a positive value.")]
    public double QuantityRequired { get; set; } = 1.0; // Default quantity

    public string IngredientName { get; set; } // Used for display when editing
}