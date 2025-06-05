using System;
using Microsoft.Data.SqlClient; 
using Microsoft.Extensions.Configuration;
using TableTab.Models; 

namespace TableTab.AccountQuery
{
    public class AccountQueryDB
    {

        private readonly string _connectionString;
        public AccountQueryDB(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<Account?> GetAccountByIdAsync(int id)
        {
            const string query = "SELECT id, name, email, password, type FROM dbo.Users WHERE id = @Id;";
            Account account = null; // Initialize to null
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
                            string name = reader.GetString(reader.GetOrdinal("name"));
                            string email = reader.GetString(reader.GetOrdinal("email"));
                            string passwordHash = reader.GetString(reader.GetOrdinal("password"));
                            string role = reader.GetString(reader.GetOrdinal("type"));

                            switch (role.ToLowerInvariant())
                            {
                                case "admin": account = new Admin(id, name, email, passwordHash); break;
                                case "chef": account = new Chef(id, name, email, passwordHash); break;
                                case "user":
                                default: account = new User(id, name, email, passwordHash); break;
                            }
                        }
                    }
                }
            }
            return account;
        }

        public async Task<bool> UpdateAccountAsync(int id, string name, string email, string role, string? newPasswordHash)
        {
            string setClause = "name = @Name, email = @Email, type = @Type";
            if (!string.IsNullOrWhiteSpace(newPasswordHash))
            {
                setClause += ", password = @PasswordHash";
            }

            string query = $"UPDATE dbo.Users SET {setClause} WHERE id = @Id;";

            Console.WriteLine($"[DEBUG] Attempting update for user ID={id}");
            Console.WriteLine($"[DEBUG] Query: {query}");
            Console.WriteLine($"[DEBUG] Parameters: name={name}, email={email}, role={role}, passwordChanged={(newPasswordHash != null)}");

            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    command.Parameters.AddWithValue("@Name", name);
                    command.Parameters.AddWithValue("@Email", email);
                    command.Parameters.AddWithValue("@Type", role);

                    if (!string.IsNullOrWhiteSpace(newPasswordHash))
                    {
                        command.Parameters.AddWithValue("@PasswordHash", newPasswordHash);
                    }

                    try
                    {
                        await connection.OpenAsync();
                        int rowsAffected = await command.ExecuteNonQueryAsync();
                        Console.WriteLine($"[DEBUG] Rows affected: {rowsAffected}");

                        if (rowsAffected == 0)
                        {
                            Console.WriteLine("[WARNING] Update failed: no rows matched the given ID.");
                        }

                        return rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[ERROR] Exception during UpdateAccountAsync: {ex.Message}");
                        return false;
                    }
                }
            }
        }


        public async Task<bool> DeleteAccountAsync(int id)
        {
            const string query = "DELETE FROM dbo.Users WHERE id = @Id;";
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

        public async Task<Account?> GetAccountByEmailAsync(string email)
        {
            // ... (Similar to your existing GetAccountByEmail, but async and returns Account or null)
            // Ensure you instantiate the correct derived type (Admin, Chef, User) based on the 'type' column.
            const string query = "SELECT id, name, email, password, type FROM dbo.Users WHERE email = @Email;";
            Account account = null;
            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Email", email);
                    await connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            int id = reader.GetInt32(reader.GetOrdinal("id"));
                            string name = reader.GetString(reader.GetOrdinal("name"));
                            string dbEmail = reader.GetString(reader.GetOrdinal("email"));
                            string passwordHash = reader.GetString(reader.GetOrdinal("password"));
                            string role = reader.GetString(reader.GetOrdinal("type"));
                            switch (role.ToLowerInvariant()) { /* ... instantiate Admin/Chef/User ... */ }
                        }
                    }
                }
            }
            return account;
        }

        public async Task<int> CreateAccountAsync(Account account)
        {
            const string query = @"
        INSERT INTO dbo.Users (name, email, password, type) 
        OUTPUT INSERTED.id 
        VALUES (@Name, @Email, @PasswordHash, @Type);";

            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", account.Name);
                    command.Parameters.AddWithValue("@Email", account.Email);
                    command.Parameters.AddWithValue("@PasswordHash", account.PasswordHash);
                    command.Parameters.AddWithValue("@Type", account.Role);

                    await connection.OpenAsync();
                    var newId = await command.ExecuteScalarAsync();
                    return newId != null ? Convert.ToInt32(newId) : 0;
                }
            }
        }
        public async Task<List<Account>> GetAllAccountsAsync()
        {
            var accounts = new List<Account>();
            const string query = "SELECT id, name, email, password, type FROM dbo.Users ORDER BY name;"; // 'password' is PasswordHash

            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand(query, connection))
                {
                    await connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            int id = reader.GetInt32(reader.GetOrdinal("id"));
                            string name = reader.GetString(reader.GetOrdinal("name"));
                            string email = reader.GetString(reader.GetOrdinal("email"));
                            string passwordHash = reader.GetString(reader.GetOrdinal("password")); // This is the HASH
                            string role = reader.GetString(reader.GetOrdinal("type"));

                            // Instantiate the correct derived type based on role
                            Account acc;
                            switch (role.ToLowerInvariant())
                            {
                                case "admin":
                                    acc = new Admin(id, name, email, passwordHash);
                                    break;
                                case "chef":
                                    acc = new Chef(id, name, email, passwordHash);
                                    break;
                                case "user":
                                default: // Default to User if role is unknown or different
                                    acc = new User(id, name, email, passwordHash);
                                    break;
                            }
                            accounts.Add(acc);
                        }
                    }
                }
            }
            return accounts;
        }

        public bool AddAccount(Account newAccount, string hashedPassword)
        {
            // This method needs adjustment too if you haven't already,
            // specifically getting the 'Role' from newAccount and using 'hashedPassword'
            string sql = @"
                INSERT INTO Users (type, name, email, password)
                VALUES (@Type, @Name, @Email, @Password);
            ";

            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        // Use Role for @Type and hashedPassword for @Password
                        command.Parameters.AddWithValue("@Type", string.IsNullOrWhiteSpace(newAccount.Role) ? "User" : newAccount.Role); // role = type
                        command.Parameters.AddWithValue("@Name", newAccount.Name);
                        command.Parameters.AddWithValue("@Email", newAccount.Email);
                        command.Parameters.AddWithValue("@Password", hashedPassword); // Use the passed hash

                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();
                        connection.Close();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"Database Error adding account: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"General Error adding account: {ex.Message}");
                return false;
            }
        }
        // --- End AddAccount ---


      
        public Account GetAccountByEmail(string email)
        {
            Account foundAccount = null; // Will hold the specific derived account instance

            // --- SQL Query 2: SELECT (Adjusted for new class) ---
            // Select columns needed for the base Account constructor
            string sql = @"
                SELECT id, type, name, email, password
                FROM Users
                WHERE email = @Email;
            ";
            // --- End SQL Query 2 ---

            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Email", email);

                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read()) // Check if any row was returned
                            {
                                // Read data from the database
                                int dbId = Convert.ToInt32(reader["id"]);
                                string dbName = reader["name"] as string;
                                string dbEmail = reader["email"] as string;
                                string dbPasswordHash = reader["password"] as string; // Map DB 'password' to PasswordHash
                                string dbRole = reader["type"] as string; // Map DB 'type' to Role

                                

                                switch (dbRole?.ToLower()) // Use ToLower for case-insensitive comparison
                                {
                                    case "admin":
                                        
                                        foundAccount = new Admin(dbId, dbName, dbEmail, dbPasswordHash);
                                        break;

                                    case "chef":
                                       
                                        foundAccount = new Chef(dbId, dbName, dbEmail, dbPasswordHash);
                                        break;

                                   
                                    case "user":
                                        foundAccount = new User(dbId, dbName, dbEmail, dbPasswordHash);
                                        break;

                                    default:
                                        
                                        Console.WriteLine($"Warning: Unknown account type '{dbRole}' found for email '{email}'.");
                                        
                                        break;
                                }
                            }
                        } 
                        connection.Close();
                    } 
                } 
            }
            catch (SqlException ex)
            {
                
                Console.WriteLine($"Database Error getting account by email: {ex.Message}");
                // foundAccount remains null
            }
            catch (Exception ex)
            {
                // Log unexpected exceptions
                Console.WriteLine($"General Error getting account by email: {ex.Message}");
                // foundAccount remains null
            }

            return foundAccount; // Return the specific derived account instance, or null
        }
    }
}