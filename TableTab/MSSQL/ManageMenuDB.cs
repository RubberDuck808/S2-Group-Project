using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient; // Recommended modern library for SQL Server
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using TableTab.ViewModels;
using Models.MenuItem_Models; // Assuming EditMenuItemViewModel is here

namespace MSSQL // Or your preferred namespace for DAL
{
    public class ManageMenuDB
    {
        private readonly string _connectionString;

        public ManageMenuDB(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

        public async Task<IEnumerable<dynamic>> GetCategoriesFromDbForSelectListAsync()
        {
            var categories = new List<dynamic>();
            // Use the correct table and column names from your first image
            // It looks like your category name column might be 'name_'
            const string query = "SELECT id, name_ FROM Categories ORDER BY name_;"; // ADJUST CategoriesTable and name_

            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand(query, connection))
                {
                    await connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            // Assuming your category ID column is 'id' and name column is 'name_'
                            categories.Add(new { Id = reader.GetInt32(reader.GetOrdinal("id")), Name = reader.GetString(reader.GetOrdinal("name_")) });
                        }
                    }
                }
            }
            return categories;
        }



        /// <summary>
        /// Adds a new menu item to the database.
        /// </summary>
        /// <returns>The ID of the newly created item, or 0 if failed.</returns>
        public async Task<int> AddItemAsync(
            int menuId, string name, string? description, decimal price, int? categoryId,
            string? imageUrl, bool availability, double? calories, double? proteins,
            double? carbohydrates, double? fats, bool milk, bool eggs, bool fish,
            bool peanuts, bool wheat, bool soybeans)
        {
            const string query = @"
                INSERT INTO Items (
                    menu_id, name, description, price, category, image_url, availability,
                    calories, proteins, carbohydrates, fats, milk, eggs, fish,
                    peanuts, wheat, soybeans
                )
                OUTPUT INSERTED.id
                VALUES (
                    @MenuId, @Name, @Description, @Price, @CategoryId, @ImageUrl, @Availability,
                    @Calories, @Proteins, @Carbohydrates, @Fats, @Milk, @Eggs, @Fish,
                    @Peanuts, @Wheat, @Soybeans
                );";

            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@MenuId", menuId);
                    command.Parameters.AddWithValue("@Name", name);
                    command.Parameters.AddWithValue("@Description", (object?)description ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Price", price);
                    command.Parameters.AddWithValue("@CategoryId", (object?)categoryId ?? DBNull.Value);
                    command.Parameters.AddWithValue("@ImageUrl", (object?)imageUrl ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Availability", availability);
                    command.Parameters.AddWithValue("@Calories", (object?)calories ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Proteins", (object?)proteins ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Carbohydrates", (object?)carbohydrates ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Fats", (object?)fats ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Milk", milk);
                    command.Parameters.AddWithValue("@Eggs", eggs);
                    command.Parameters.AddWithValue("@Fish", fish);
                    command.Parameters.AddWithValue("@Peanuts", peanuts);
                    command.Parameters.AddWithValue("@Wheat", wheat);
                    command.Parameters.AddWithValue("@Soybeans", soybeans);

                    await connection.OpenAsync();
                    var newId = await command.ExecuteScalarAsync();
                    return newId != null ? Convert.ToInt32(newId) : 0;
                }
            }
        }

        /// <summary>
        /// Updates an existing menu item in the database.
        /// </summary>
        /// <returns>True if the update was successful (at least one row affected), false otherwise.</returns>
        public async Task<bool> UpdateItemAsync(
            int id, string name, string? description, decimal price, /*int? category,*/
            string? imageUrl, bool availability, double? calories, double? proteins,
            double? carbohydrates, double? fats, bool milk, bool eggs, bool fish,
            bool peanuts, bool wheat, bool soybeans)
        {
            // The image_url update is tricky: only update if imageUrl is not null or empty,
            // or always update with the provided value (which could be null to clear it).
            // The BLL (MenuItemService) now determines the correct imageUrl to pass (new, old, or null).
            const string query = @"
                UPDATE Items SET
                    name = @Name,
                    description = @Description,
                    price = @Price,
                    image_url = @ImageUrl,
                    availability = @Availability,
                    calories = @Calories,
                    proteins = @Proteins,
                    carbohydrates = @Carbohydrates,
                    fats = @Fats,
                    milk = @Milk,
                    eggs = @Eggs,
                    fish = @Fish,
                    peanuts = @Peanuts,
                    wheat = @Wheat,
                    soybeans = @Soybeans
                WHERE id = @Id;";

            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    /*category = @Category,*/
                    command.Parameters.AddWithValue("@Name", name);
                    command.Parameters.AddWithValue("@Description", (object?)description ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Price", price);
                    /*command.Parameters.AddWithValue("@Category", (object?)category ?? DBNull.Value);*/
                    command.Parameters.AddWithValue("@ImageUrl", (object?)imageUrl ?? DBNull.Value); // BLL ensures this is the correct value
                    command.Parameters.AddWithValue("@Availability", availability);
                    command.Parameters.AddWithValue("@Calories", (object?)calories ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Proteins", (object?)proteins ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Carbohydrates", (object?)carbohydrates ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Fats", (object?)fats ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Milk", milk);
                    command.Parameters.AddWithValue("@Eggs", eggs);
                    command.Parameters.AddWithValue("@Fish", fish);
                    command.Parameters.AddWithValue("@Peanuts", peanuts);
                    command.Parameters.AddWithValue("@Wheat", wheat);
                    command.Parameters.AddWithValue("@Soybeans", soybeans);

                    await connection.OpenAsync();
                    int rowsAffected = await command.ExecuteNonQueryAsync();
                    return rowsAffected > 0;
                }
            }
        }

        /// <summary>
        /// Deletes a menu item from the database.
        /// </summary>
        /// <returns>True if the deletion was successful (at least one row affected), false otherwise.</returns>
        public async Task<bool> DeleteItemAsync(int id)
        {
            const string query = "DELETE FROM Items WHERE id = @Id;";
            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    await connection.OpenAsync();
                    int rowsAffected = await command.ExecuteNonQueryAsync();
                    return rowsAffected > 0;
                }
            }
        }

        /// <summary>
        /// Retrieves a menu item by its ID and maps it to an EditMenuItemViewModel.
        /// </summary>
        /// <returns>An EditMenuItemViewModel if found, otherwise null.</returns>
        public async Task<EditMenuItemViewModel?> GetItemByIdAsync(int id)
        {
            const string query = @"
                SELECT id, menu_id, name, description, price, category, image_url, availability,
                       calories, proteins, carbohydrates, fats, milk, eggs, fish,
                       peanuts, wheat, soybeans
                FROM Items
                WHERE id = @Id;";

            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    await connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return new EditMenuItemViewModel
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("id")),
                                MenuId = reader.GetInt32(reader.GetOrdinal("menu_id")),
                                Name = reader.GetString(reader.GetOrdinal("name")),
                                Description = reader.IsDBNull(reader.GetOrdinal("description")) ? null : reader.GetString(reader.GetOrdinal("description")),
                                Price = reader.GetDecimal(reader.GetOrdinal("price")), // Price is decimal, so GetDecimal is correct.
                                CategoryId = reader.IsDBNull(reader.GetOrdinal("category")) ? null : reader.GetInt32(reader.GetOrdinal("category")),
                                Availability = reader.GetBoolean(reader.GetOrdinal("availability")),

                                // === CORRECTED NUTRITION READING ===
                                Calories = reader.IsDBNull(reader.GetOrdinal("calories"))
             ? (double?)null
        : (double)reader.GetDecimal(reader.GetOrdinal("calories")), // Read as decimal, cast to double

                                Proteins = reader.IsDBNull(reader.GetOrdinal("proteins"))
        ? (double?)null
        : (double)reader.GetDecimal(reader.GetOrdinal("proteins")), // Read as decimal, cast to double

                                Carbohydrates = reader.IsDBNull(reader.GetOrdinal("carbohydrates"))
        ? (double?)null
        : (double)reader.GetDecimal(reader.GetOrdinal("carbohydrates")), // Read as decimal, cast to double

                                Fats = reader.IsDBNull(reader.GetOrdinal("fats"))
        ? (double?)null
        : (double)reader.GetDecimal(reader.GetOrdinal("fats")), // Read as decimal, cast to double
                                                                // === END CORRECTION ===

                                Milk = reader.GetBoolean(reader.GetOrdinal("milk")),
                                Eggs = reader.GetBoolean(reader.GetOrdinal("eggs")),
                                Fish = reader.GetBoolean(reader.GetOrdinal("fish")),
                                Peanuts = reader.GetBoolean(reader.GetOrdinal("peanuts")),
                                Wheat = reader.GetBoolean(reader.GetOrdinal("wheat")),
                                Soybeans = reader.GetBoolean(reader.GetOrdinal("soybeans"))
                            };
                        }
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Retrieves the image URL for a specific menu item.
        /// </summary>
        /// <returns>The image URL string if found and not null, otherwise null.</returns>
        public async Task<string?> GetItemImageUrlAsync(int id)
        {
            const string query = "SELECT image_url FROM Items WHERE id = @Id;";
            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    await connection.OpenAsync();
                    var result = await command.ExecuteScalarAsync();
                    return result != null && result != DBNull.Value ? result.ToString() : null;
                }
            }
        }

        /// <summary>
        /// Retrieves items (Id and Name) suitable for populating a SelectList.
        /// </summary>
        public async Task<IEnumerable<dynamic>> GetItemsForSelectListAsync()
        {
            var items = new List<dynamic>();
            const string query = "SELECT id, name FROM Items ORDER BY name;"; // Order for better UX

            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand(query, connection))
                {
                    await connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            items.Add(new { Id = reader.GetInt32(0), Name = reader.GetString(1) });
                        }
                    }
                }
            }
            return items;
        }

        /// <summary>
        /// Retrieves menus (Id and Name) suitable for populating a SelectList.
        /// Assumes a 'Menus' table exists with 'id' and 'name' columns.
        /// </summary>
        public async Task<IEnumerable<dynamic>> GetMenusForSelectListAsync()
        {
            var menus = new List<dynamic>();
            // Adjust table and column names if your Menus table is different
            const string query = "SELECT id, name FROM Menus ORDER BY name;";

            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand(query, connection))
                {
                    await connection.OpenAsync();
                    try
                    {
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                menus.Add(new { Id = reader.GetInt32(0), Name = reader.GetString(1) });
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        // Handle cases where 'Menus' table might not exist or query is wrong
                        Console.WriteLine($"Error fetching menus for select list: {ex.Message}");
                        // Optionally, return an empty list or re-throw a more specific exception
                        // For now, returning empty if there's an issue.
                    }
                }
            }
            return menus;
        }

        public async Task<List<EditMenuItemViewModel>> GetItemsAsync()
        {
            const string query = @"
        SELECT id, menu_id, name, description, price, category, image_url, availability,
               calories, proteins, carbohydrates, fats, milk, eggs, fish,
               peanuts, wheat, soybeans
        FROM Items;";

            var items = new List<EditMenuItemViewModel>();

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(query, connection))
            {
                await connection.OpenAsync();
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        items.Add(new EditMenuItemViewModel
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("id")),
                            MenuId = reader.GetInt32(reader.GetOrdinal("menu_id")),
                            Name = reader.GetString(reader.GetOrdinal("name")),
                            Description = reader.IsDBNull(reader.GetOrdinal("description")) ? null : reader.GetString(reader.GetOrdinal("description")),
                            Price = reader.GetDecimal(reader.GetOrdinal("price")),
                            CategoryId = reader.IsDBNull(reader.GetOrdinal("category")) ? null : reader.GetInt32(reader.GetOrdinal("category")),
                            Availability = reader.GetBoolean(reader.GetOrdinal("availability")),

                            Calories = reader.IsDBNull(reader.GetOrdinal("calories")) ? (double?)null : (double)reader.GetDecimal(reader.GetOrdinal("calories")),
                            Proteins = reader.IsDBNull(reader.GetOrdinal("proteins")) ? (double?)null : (double)reader.GetDecimal(reader.GetOrdinal("proteins")),
                            Carbohydrates = reader.IsDBNull(reader.GetOrdinal("carbohydrates")) ? (double?)null : (double)reader.GetDecimal(reader.GetOrdinal("carbohydrates")),
                            Fats = reader.IsDBNull(reader.GetOrdinal("fats")) ? (double?)null : (double)reader.GetDecimal(reader.GetOrdinal("fats")),

                            Milk = reader.GetBoolean(reader.GetOrdinal("milk")),
                            Eggs = reader.GetBoolean(reader.GetOrdinal("eggs")),
                            Fish = reader.GetBoolean(reader.GetOrdinal("fish")),
                            Peanuts = reader.GetBoolean(reader.GetOrdinal("peanuts")),
                            Wheat = reader.GetBoolean(reader.GetOrdinal("wheat")),
                            Soybeans = reader.GetBoolean(reader.GetOrdinal("soybeans"))
                        });
                    }
                }
            }

            return items;
        }
    }
}