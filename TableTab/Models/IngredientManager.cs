namespace TableTab.Models
{
    public class IngredientManager
    {
        List<Ingredient> ingredients = new List<Ingredient>();
        public void AddIngredient(Ingredient ingredient)
        {
            ingredients.Add(ingredient);
        }
    }
}
