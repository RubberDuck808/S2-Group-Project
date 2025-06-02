using Microsoft.Data.SqlClient;
using Models;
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
                        categoryItems.Add(new CategoryItem(rdr.GetInt32(0),rdr.GetString(1), rdr.IsDBNull(2)? null :rdr.GetString(2)));
                    }

                }
            }
            return categoryItems;
        }

        public async Task<int> InsertIntoCategories(string name, string path)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                 await connection.OpenAsync();

                var commandText = @"INSERT INTO Categories(name_, image_path) 
                    OUTPUT INSERTED.Id
                    VALUES(@name, @path)";

                using (var command = new SqlCommand(commandText, connection))
                {
                    command.Parameters.AddWithValue("@name", name);
                    command.Parameters.AddWithValue("@path", path ?? (object)DBNull.Value);

                    var newId = await command.ExecuteScalarAsync();
                    return newId != null ? Convert.ToInt32(newId) : 0;
                }
            }
        }

        public async Task<int> EditCategories(string name, string path)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                var commandText = @"UPDATE Categories
SET name_ = @name, image_path = @path
WHERE Id = @id;";

                using (var command = new SqlCommand(commandText, connection))
                {
                    command.Parameters.AddWithValue("@name", name);
                    command.Parameters.AddWithValue("@path", path ?? (object)DBNull.Value);

                    var newId = await command.ExecuteScalarAsync();
                    return newId != null ? Convert.ToInt32(newId) : 0;
                }
            }
        }

        public async Task<bool> UpdateCategoryAsync(int? id, string? name, string? path)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var updateParts = new List<string>();
            var parameters = new List<SqlParameter>();

            if (!string.IsNullOrWhiteSpace(name))
            {
                updateParts.Add("name_ = @name");
                parameters.Add(new SqlParameter("@name", name));
            }

            if (!string.IsNullOrWhiteSpace(path))
            {
                updateParts.Add("image_path = @path");
                parameters.Add(new SqlParameter("@path",path));
            }

            if (updateParts.Count == 0)
                return false; // Nothing to update

            var commandText = $@"
        UPDATE Categories
        SET {string.Join(", ", updateParts)}
        WHERE Id = @id";

            parameters.Add(new SqlParameter("@id", id));

            using var command = new SqlCommand(commandText, connection);
            command.Parameters.AddRange(parameters.ToArray());

            int rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var parameters = new List<SqlParameter>();

            var commandText = $@"
        Delete Categories
        WHERE Id = @id";

            parameters.Add(new SqlParameter("@id", id));

            using var command = new SqlCommand(commandText, connection);
            command.Parameters.AddRange(parameters.ToArray());

            int rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }
    }
}
