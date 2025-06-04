using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TableTab.Models;
using DTO;

namespace MSSQL
{
    public class IngredientQueryDB
    {
        private readonly string _connection;

        public IngredientQueryDB(IConfiguration configuration)
        {
            _connection = configuration.GetConnectionString("DefaultConnection")
                          ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }
        public Restaurant? GetRestaurantById(int id)
        {

            using (SqlConnection conn = new SqlConnection(_connection))
            {
                conn.Open();
                string sql = @"SELECT [id], [owner_id], [name], [location], [contact], [publicKey]
                       FROM [dbi546325_dbtabletap].[dbo].[Restaurants]
                       WHERE [id] = @id";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        
                        if (reader.Read())
                        {


                            int id1 = reader.GetInt32(0);
                            int ownerId = reader.GetInt32(1);
                            string name = reader.GetString(2);
                            string location = reader.GetString(3);
                            string contact = reader.GetString(4);
                            //string publicKey = reader.GetString(5);
                            User user = new User(id1);
                            Restaurant restaurant = new Restaurant(id1,name,location,contact,user);
                            return restaurant;
                        }
                    }
                }
            }

            return null; // Not found
        }
        public void AddIngredient(int restaurantId, string name, double quantity)
        {

            using (SqlConnection conn = new SqlConnection(_connection))
            {
                conn.Open();

                string sql = @"
            INSERT INTO Ingredients (
                restaurant_id,
                name,
                quantity
            )
            VALUES (
                @restaurant_id,
                @name,
                @quantity
            );";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@restaurant_id", restaurantId);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@quantity", quantity);

                    cmd.ExecuteNonQuery();
                }
            }
        }
        public List<Ingredient> GetAllIngredients(Restaurant restaurant)
        { 
            var ingredients = new List<Ingredient>();

            using (SqlConnection conn = new SqlConnection(_connection))
            {
                conn.Open();

                string sql = @"
            SELECT id, restaurant_id, name, quantity
            FROM Ingredients
            WHERE restaurant_id = @restaurantId;";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@restaurantId", restaurant.Id);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {

                            int Id = reader.GetInt32(0);

                            string Name = reader.GetString(2);
                            double Quantity = (double)reader.GetDecimal(3);
                            Ingredient ing = new Ingredient(Id,restaurant,Name,Quantity);
                            ingredients.Add(ing);
                        }
                    }
                }
            }

            return ingredients;
        }
        public void UpdateIngredient(Ingredient ingredient)
        {
            using (SqlConnection connection = new SqlConnection(_connection))
            {
                string query = @"UPDATE Ingredients
                         SET name = @name,
                             quantity = @quantity
                         WHERE id = @id";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", ingredient.Id);
                    command.Parameters.AddWithValue("@name", ingredient.Name);
                    command.Parameters.AddWithValue("@quantity", ingredient.Quantity);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public List<IngredientSuggestion> SearchIngredientsByName(int restaurantId, string searchTerm)
        {
            var suggestions = new List<IngredientSuggestion>();
            if (string.IsNullOrWhiteSpace(searchTerm) || searchTerm.Length < 2) // Minimum search term length
            {
                return suggestions;
            }

            using (SqlConnection conn = new SqlConnection(_connection))
            {
                conn.Open();
                // Query to find ingredients by name for a specific restaurant
                string sql = @"
            SELECT id, name
            FROM Ingredients
            WHERE restaurant_id = @restaurantId AND name LIKE @searchTerm + '%';";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@restaurantId", restaurantId);
                    cmd.Parameters.AddWithValue("@searchTerm", searchTerm.Trim()); // Trim search term

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            suggestions.Add(new IngredientSuggestion
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1)
                            });
                        }
                    }
                }
            }
            return suggestions;
        }
        public void DeleteIngredient(int id)
        {
            using (SqlConnection connection = new SqlConnection(_connection))
            {
                connection.Open();
                string query = "DELETE FROM Ingredients WHERE id = @id";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
