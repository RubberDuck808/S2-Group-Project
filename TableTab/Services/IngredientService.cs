using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MSSQL;
using TableTab.Models;

namespace TableTab.Services
{
    public class IngredientService
    {
        private readonly IngredientQueryDB _IngredientQueryDB;
        Restaurant restaurant;
        public IngredientService()
        {
            restaurant = _IngredientQueryDB.GetRestaurantById(1);
        }
        public void AddIngredient(Ingredient ingredient)
        {
            ingredient.Restaurant = restaurant;
            _IngredientQueryDB.AddIngredient(ingredient.Restaurant.Id, ingredient.Name,ingredient.Quantity);
        }
    }
}
