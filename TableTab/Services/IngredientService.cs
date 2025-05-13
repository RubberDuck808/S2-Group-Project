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
        public IngredientService(IngredientQueryDB ingredientQueryDB)
        {
            _IngredientQueryDB = ingredientQueryDB;
            restaurant = _IngredientQueryDB.GetRestaurantById(1);
        }
        public void AddIngredient(Ingredient ingredient)
        {
            ingredient.Restaurant = restaurant;
            _IngredientQueryDB.AddIngredient(ingredient.Restaurant.Id, ingredient.Name,ingredient.Quantity);
        }
        public List<Ingredient>? GetIngredients()
        {
            List<Ingredient> ingredients = _IngredientQueryDB.GetAllIngredients(restaurant);
            return ingredients;
        }
        public void UpdateIngredient(Ingredient ingredient)
        {
            ingredient.Restaurant = restaurant;
            _IngredientQueryDB.UpdateIngredient(ingredient);
        }
        public void DeleteIngredient(int ingredientId)
        {
            _IngredientQueryDB.DeleteIngredient(ingredientId);
        }
    }
}
