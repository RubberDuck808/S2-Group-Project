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