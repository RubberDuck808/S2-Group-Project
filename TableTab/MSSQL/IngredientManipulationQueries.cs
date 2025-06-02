using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TableTab.Data;

namespace MSSQL
{
    public class IngredientManipulationQueries
    {

        private readonly string _connection;
        private readonly ILogger<DBHelper> _logger;

        public IngredientManipulationQueries(IConfiguration configuration, ILogger<DBHelper> logger)
        {
            ArgumentNullException.ThrowIfNull(configuration);
            ArgumentNullException.ThrowIfNull(logger); 

            _connection = configuration.GetConnectionString("DefaultConnection")
                          ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            _logger = logger; // Assign logger
        }
        public bool AreIngredientsInStockForItem(int itemId)
        {
            using (var connection = new SqlConnection(_connection))
            {
                connection.Open();

                var query = @"
            SELECT 
                ii.ingredient_id, 
                ii.quantity_required, 
                i.quantity AS stock
            FROM Item_Ingredients ii
            INNER JOIN Ingredients i ON ii.ingredient_id = i.id
            WHERE ii.item_id = @ItemId";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ItemId", itemId);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // If quantity_required is NULL, treat it as 1.0
                            decimal quantityRequired = reader.IsDBNull(reader.GetOrdinal("quantity_required"))
                                ? 1.0m
                                : reader.GetDecimal(reader.GetOrdinal("quantity_required"));

                            decimal stock = reader.GetDecimal(reader.GetOrdinal("stock"));

                            if (stock < quantityRequired)
                            {
                                return false; // Not enough of this ingredient
                            }
                        }
                    }
                }
            }

            return true; // All ingredients are in stock
        }

        public void DeductIngredientsForItem(int itemId)
        {
            using (var connection = new SqlConnection(_connection))
            {
                connection.Open();

                var selectQuery = @"
            SELECT 
                ii.ingredient_id, 
                ii.quantity_required
            FROM Item_Ingredients ii
            WHERE ii.item_id = @ItemId";

                var ingredientData = new List<(int ingredientId, decimal quantityRequired)>();

                using (var selectCommand = new SqlCommand(selectQuery, connection))
                {
                    selectCommand.Parameters.AddWithValue("@ItemId", itemId);

                    using (var reader = selectCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int ingredientId = reader.GetInt32(reader.GetOrdinal("ingredient_id"));
                            decimal quantityRequired = reader.IsDBNull(reader.GetOrdinal("quantity_required"))
                                ? 1.0m
                                : reader.GetDecimal(reader.GetOrdinal("quantity_required"));

                            ingredientData.Add((ingredientId, quantityRequired));
                        }
                    }
                }

                foreach (var (ingredientId, quantityRequired) in ingredientData)
                {
                    var updateQuery = @"
                UPDATE Ingredients
                SET quantity = quantity - @QuantityUsed
                WHERE id = @IngredientId";

                    using (var updateCommand = new SqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@QuantityUsed", quantityRequired);
                        updateCommand.Parameters.AddWithValue("@IngredientId", ingredientId);
                        updateCommand.ExecuteNonQuery();
                    }
                }
            }
        }

    }
}
