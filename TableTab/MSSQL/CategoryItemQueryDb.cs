using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TableTab.Models;

namespace MSSQL
{
    public class CategoryItemQueryDb
    {
        private readonly string _connectionString;

        public CategoryItemQueryDb(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public async Task<List<CategoryItem>> GetCategories()
        {
            List<CategoryItem> categoryItems= new List<CategoryItem>();

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                var commandText = @"select * from Categories";

                using (var command = new SqlCommand(commandText, connection))
                {
                    SqlDataReader rdr = command.ExecuteReader();

                    while (rdr.Read()) 
                    {
                        categoryItems.Add(new CategoryItem(rdr.GetInt32(0),rdr.GetString(1)));
                    }

                }
            }
            return categoryItems;
        }

      
    }
}
