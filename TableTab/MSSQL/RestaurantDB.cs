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

    }

}
