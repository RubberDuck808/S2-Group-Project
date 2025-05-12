using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TableTab.Models;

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
                            string publicKey = reader.GetString(5);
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
    }
}
