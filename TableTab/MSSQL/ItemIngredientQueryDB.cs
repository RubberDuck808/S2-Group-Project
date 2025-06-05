// Create ItemIngredientQueryDB.cs or add to an existing DB access class
// Ensure you have 'using Microsoft.Data.SqlClient;' and 'using Microsoft.Extensions.Configuration;'

using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Models.MenuItem_Models;

public class ItemIngredientQueryDB
{
    private readonly string _connection;

    public ItemIngredientQueryDB(IConfiguration configuration)
    {
        _connection = configuration.GetConnectionString("DefaultConnection")
                      ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
    }

    public async Task AddItemIngredientAsync(int itemId, int ingredientId, double quantityRequired)
    {
        using (SqlConnection conn = new SqlConnection(_connection))
        {
            await conn.OpenAsync();
            // Ensure column names match your Item_Ingredients table
            string sql = @"
                INSERT INTO [dbo].[Item_Ingredients] (item_id, ingredient_id, quantity_required)
                VALUES (@itemId, @ingredientId, @quantityRequired);";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@itemId", itemId);
                cmd.Parameters.AddWithValue("@ingredientId", ingredientId);
                cmd.Parameters.AddWithValue("@quantityRequired", quantityRequired);
                await cmd.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task RemoveAllIngredientsForItemAsync(int itemId)
    {
        using (SqlConnection conn = new SqlConnection(_connection))
        {
            await conn.OpenAsync();
            string sql = "DELETE FROM [dbo].[Item_Ingredients] WHERE item_id = @itemId;";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@itemId", itemId);
                await cmd.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task<List<ItemIngredientInputModel>> GetIngredientsForItemAsync(int itemId)
    {
        var itemIngredients = new List<ItemIngredientInputModel>();
        using (SqlConnection conn = new SqlConnection(_connection))
        {
            await conn.OpenAsync();
            string sql = @"
                SELECT ii.ingredient_id, i.name, ii.quantity_required
                FROM [dbo].[Item_Ingredients] ii
                JOIN [dbo].[Ingredients] i ON ii.ingredient_id = i.id
                WHERE ii.item_id = @itemId;";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@itemId", itemId);
                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        itemIngredients.Add(new ItemIngredientInputModel
                        {
                            IngredientId = reader.GetInt32(0),
                            IngredientName = reader.GetString(1),
                            QuantityRequired = Convert.ToDouble(reader.GetDecimal(2)) // Ensure correct type conversion
                        });
                    }
                }
            }
        }
        return itemIngredients;
    }
}