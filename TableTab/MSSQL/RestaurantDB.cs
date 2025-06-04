using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TableTab.Models;

namespace MSSQL
{
    public class RestaurantDB
    {


        private readonly string _connectionString;
        public RestaurantDB(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<List<Restaurant>> GetRestaurants()
        {
            List<Restaurant> restaurants = new List<Restaurant>();

            string sql = @"
                select id,[name], location from Restaurants
            ";
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read()) { 
                                restaurants.Add(new Restaurant(reader.GetInt32(0), reader.GetString(1), reader.GetString(2)));

                            }
                    }
                    }
                }
                return restaurants;
        }
        // NEW METHOD: Get a restaurant by owner's user ID
        // Assumes 'owner_id' column in 'Restaurants' table is an INT.
        // Adjust data type of ownerUserId and parameter if your user ID is different (e.g., string/GUID).
        public async Task<Restaurant?> GetRestaurantByOwnerUserIdAsync(int ownerUserId)
        {
            Restaurant? restaurant = null;
            // Ensure these column names match your 'Restaurants' table
            // The constructor Restaurant(id, name, location) is based on your GetRestaurants() method.
            string sql = @"
                SELECT id, [name], location 
                FROM dbo.Restaurants 
                WHERE owner_id = @OwnerUserId"; // IMPORTANT: Ensure 'owner_id' is the correct column name

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@OwnerUserId", ownerUserId);
                    await connection.OpenAsync();
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            restaurant = new Restaurant(
                                reader.GetInt32(reader.GetOrdinal("id")),
                                reader.GetString(reader.GetOrdinal("name")),
                                reader.GetString(reader.GetOrdinal("location"))
                            );
                            // If your Restaurant model has an OwnerId property and you want to populate it:
                            // restaurant.OwnerId = ownerUserId; (or read it from DB if selected)
                        }
                    }
                }
            }
            return restaurant;
        }
    }
}

   