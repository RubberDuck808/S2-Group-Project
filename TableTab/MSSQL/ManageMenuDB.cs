using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient; // Recommended modern library for SQL Server
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using TableTab.ViewModels;
using Models.MenuItem_Models;
using TableTab.Models;
using DTO; // Assuming EditMenuItemViewModel is here

namespace MSSQL // Or your preferred namespace for DAL
{
    public class ManageMenuDB
    {
        private readonly string _connectionString;

        // Constructor for ManageMenuDB - it should get the connection string
        public ManageMenuDB(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new InvalidOperationException(
                                    "Connection string 'DefaultConnection' not found in ManageMenuDB configuration.");
        }
        public async Task<List<Menu>> GetCategoriesFromDbForSelectListAsync()
        {
            var categories = new List<Menu>();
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
                            categories.Add(new Menu(  reader.GetInt32(reader.GetOrdinal("id")),  reader.GetString(reader.GetOrdinal("name_")) ));
                        }
                    }
                }
            }
            return categories;
        }

        //public async Task<IEnumerable<dynamic>> GetCategoriesFromDbForSelectListAsync()
        //{
        //    var categoryDb = new CategoryItemQueryDb(_connectionString);
        //    var categories = await categoryDb.GetCategories();

        //    return categories.Select(c => new
        //    {
        //        Value = c.Id,
        //        Text = c.Name
        //    });
        //}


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
            int id, int menu, string name, string? description, decimal price, int? category,
            string? imageUrl, bool availability, double? calories, double? proteins,
            double? carbohydrates, double? fats, bool milk, bool eggs, bool fish,
            bool peanuts, bool wheat, bool soybeans)
        {
            // The image_url update is tricky: only update if imageUrl is not null or empty,
            // or always update with the provided value (which could be null to clear it).
            // The BLL (MenuItemService) now determines the correct imageUrl to pass (new, old, or null).
            const string query = @"
                UPDATE Items 
        SET name = @Name,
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
            soybeans = @Soybeans,
            menu_id = @MenuId,
            category = @CategoryId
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
                    command.Parameters.AddWithValue("@CategoryId", (object?)category ?? DBNull.Value);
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
                    command.Parameters.AddWithValue("@MenuId", menu);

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
        SELECT 
            i.id, 
            i.menu_id as MenuId, 
            m.name as MenuName,
            i.name, 
            i.description, 
            i.price, 
            i.category as CategoryId, 
            c.name_ as CategoryName,
            i.availability,
            i.calories, 
            i.proteins, 
            i.carbohydrates, 
            i.fats, 
            i.milk, 
            i.eggs, 
            i.fish,
            i.peanuts, 
            i.wheat, 
            i.soybeans
        FROM Items i
        LEFT JOIN Menus m ON i.menu_id = m.id
        LEFT JOIN Categories c ON i.category = c.id
        WHERE i.id = @Id";

            using (var connection = new SqlConnection(_connectionString))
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
                            MenuId = reader.GetInt32(reader.GetOrdinal("MenuId")),
                            Name = reader.GetString(reader.GetOrdinal("name")),
                            Description = reader.IsDBNull(reader.GetOrdinal("description"))
                                ? null : reader.GetString(reader.GetOrdinal("description")),
                            Price = reader.GetDecimal(reader.GetOrdinal("price")),
                            CategoryId = reader.GetInt32(reader.GetOrdinal("CategoryId")),
                            Availability = reader.GetBoolean(reader.GetOrdinal("availability")),
                            Calories = reader.IsDBNull(reader.GetOrdinal("calories"))
                                ? (double?)null : Convert.ToDouble(reader.GetDecimal(reader.GetOrdinal("calories"))),
                            Proteins = reader.IsDBNull(reader.GetOrdinal("proteins"))
                                ? (double?)null : Convert.ToDouble(reader.GetDecimal(reader.GetOrdinal("proteins"))),
                            Carbohydrates = reader.IsDBNull(reader.GetOrdinal("carbohydrates"))
                                ? (double?)null : Convert.ToDouble(reader.GetDecimal(reader.GetOrdinal("carbohydrates"))),
                            Fats = reader.IsDBNull(reader.GetOrdinal("fats"))
                                ? (double?)null : Convert.ToDouble(reader.GetDecimal(reader.GetOrdinal("fats"))),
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
        public async Task<List<Menu>> GetMenusForSelectListAsync()
        {
            var menus = new List<Menu>();
            const string query = "SELECT id, name FROM Menus ORDER BY name;";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(query, connection))
            {
                await connection.OpenAsync();
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        menus.Add(new Menu(reader.GetInt32(0), reader.GetString(1)));
                    }
                }
            }

            return menus;
        }
        public async Task<MenuDetailsDto?> GetMenuDetailsFromDbAsync(int menuId)
        {
            MenuDetailsDto? menuDetails = null;
            // This query assumes your Menus table has 'Id', 'Name', and 'restaurant_id'
            string sql = "SELECT id, name, restaurant_id FROM dbo.Menus WHERE id = @MenuId";

            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@MenuId", menuId);
                    await connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            menuDetails = new MenuDetailsDto
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("id")),
                                Name = reader.GetString(reader.GetOrdinal("name")),
                                // This must match the column name in the SELECT statement
                                RestaurantId = reader.GetInt32(reader.GetOrdinal("restaurant_id"))
                            };
                        }
                    }
                }
            }
            return menuDetails;
        }

        public async Task<List<EditMenuItemViewModel>> GetItemsAsync()
        {
            const string query = @"
        SELECT i.id as id, m.id as menu_id, m.name as menu_name, 
               i.name as name, i.description as description, price,
               c.id as category_id, c.name_ as category, image_url, availability,
               calories, proteins, carbohydrates, fats, 
               milk, eggs, fish, peanuts, wheat, soybeans
        FROM Items i 
        JOIN Categories as c on c.id = i.category
        JOIN Menus as m on m.id = i.menu_id";

            var items = new List<EditMenuItemViewModel>();

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                using (var command = new SqlCommand(query, connection))
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var item = new EditMenuItemViewModel
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("id")),
                            MenuId = reader.GetInt32(reader.GetOrdinal("menu_id")),
                            Menus = new List<Menu>
                    {
                        new Menu(
                            reader.GetInt32(reader.GetOrdinal("menu_id")),
                            reader.GetString(reader.GetOrdinal("menu_name"))
                        )
                    },
                            Name = reader.GetString(reader.GetOrdinal("name")),
                            Description = reader.IsDBNull(reader.GetOrdinal("description"))
                                ? null
                                : reader.GetString(reader.GetOrdinal("description")),
                            Price = reader.GetDecimal(reader.GetOrdinal("price")),
                            CategoryId = reader.GetInt32(reader.GetOrdinal("category_id")),
                            Categories = new List<CategoryItem>
                    {
                        new CategoryItem(
                            reader.GetInt32(reader.GetOrdinal("category_id")),
                            reader.GetString(reader.GetOrdinal("category"))
                        )
                    },
                            Availability = reader.GetBoolean(reader.GetOrdinal("availability")),
                            Image = reader.IsDBNull(reader.GetOrdinal("image_url"))
                                ? null
                                : reader.GetString(reader.GetOrdinal("image_url")),
                            Calories = reader.IsDBNull(reader.GetOrdinal("calories"))
                                ? (double?)null
                                : (double)reader.GetDecimal(reader.GetOrdinal("calories")),
                            Proteins = reader.IsDBNull(reader.GetOrdinal("proteins"))
                                ? (double?)null
                                : (double)reader.GetDecimal(reader.GetOrdinal("proteins")),
                            Carbohydrates = reader.IsDBNull(reader.GetOrdinal("carbohydrates"))
                                ? (double?)null
                                : (double)reader.GetDecimal(reader.GetOrdinal("carbohydrates")),
                            Fats = reader.IsDBNull(reader.GetOrdinal("fats"))
                                ? (double?)null
                                : (double)reader.GetDecimal(reader.GetOrdinal("fats")),
                            // Set the boolean properties directly
                            Milk = reader.GetBoolean(reader.GetOrdinal("milk")),
                            Eggs = reader.GetBoolean(reader.GetOrdinal("eggs")),
                            Fish = reader.GetBoolean(reader.GetOrdinal("fish")),
                            Peanuts = reader.GetBoolean(reader.GetOrdinal("peanuts")),
                            Wheat = reader.GetBoolean(reader.GetOrdinal("wheat")),
                            Soybeans = reader.GetBoolean(reader.GetOrdinal("soybeans"))
                        };

                        // Now populate the Allergies dictionary
                        item.AddAll();
                        items.Add(item);
                    }
                }
            }

            return items;
        }
    }
}