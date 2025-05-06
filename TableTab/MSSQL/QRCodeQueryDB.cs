
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using TableTab.Models; 

namespace MSSQL 
{
    public class QRCodeQueryDB
    {
        private readonly string _connectionString;
        private const string DateFormatForDb = "yyyy-MM-dd";

        public QRCodeQueryDB(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public async Task<List<TableViewModel>> GetTablesByRestaurantAsync(int restaurantId)
        {
            var tables = new List<TableViewModel>();
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                // Ensure these column names exactly match your database schema
                var commandText = @"SELECT id, restaurant_id, qr_code, table_number, unique_id_UUID, CreatedDate 
                                    FROM Tables 
                                    WHERE restaurant_id = @RestaurantId 
                                    ORDER BY table_number"; // Or any other preferred order
                using (var command = new SqlCommand(commandText, connection))
                {
                    command.Parameters.AddWithValue("@RestaurantId", restaurantId);
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        // Get column ordinals once for efficiency
                        int idOrdinal = reader.GetOrdinal("id");
                        int restaurantIdOrdinal = reader.GetOrdinal("restaurant_id");
                        int qrCodeOrdinal = reader.GetOrdinal("qr_code");
                        int tableNumberOrdinal = reader.GetOrdinal("table_number");
                        int uniqueIdUuidOrdinal = reader.GetOrdinal("unique_id_UUID");
                        int createdDateOrdinal = reader.GetOrdinal("CreatedDate");

                        while (await reader.ReadAsync())
                        {
                            // Handle CreatedDate (NCHAR(10), Nullable)
                            string createdDateString = reader.IsDBNull(createdDateOrdinal) ? null : reader.GetString(createdDateOrdinal);
                            DateTime parsedCreatedDate = DateTime.MinValue; // Default value
                            if (!string.IsNullOrEmpty(createdDateString) &&
                                DateTime.TryParseExact(createdDateString, DateFormatForDb, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime tempDate))
                            {
                                parsedCreatedDate = tempDate;
                            }

                            tables.Add(new TableViewModel
                            {
                                DbId = reader.GetInt32(idOrdinal),
                                RestaurantId = reader.GetInt32(restaurantIdOrdinal),
                                QrCodeImagePath = reader.IsDBNull(qrCodeOrdinal) ? null : reader.GetString(qrCodeOrdinal),
                                // Handle table_number (VARCHAR(50)), check for DBNull
                                UserInputTableNumber = reader.IsDBNull(tableNumberOrdinal) ? null : reader.GetString(tableNumberOrdinal),
                                UniqueIdUUID = reader.IsDBNull(uniqueIdUuidOrdinal) ? null : reader.GetString(uniqueIdUuidOrdinal),
                                CreatedDate = parsedCreatedDate
                            });
                        }
                    }
                }
            }
            return tables;
        }

        public async Task<int> AddTableAsync(int restaurantId, string userInputTableNumberString, string relativeImagePathToStore)
        {
            if (string.IsNullOrWhiteSpace(userInputTableNumberString))
            {
                throw new ArgumentNullException(nameof(userInputTableNumberString), "Table number cannot be empty.");
            }
            if (userInputTableNumberString.Length > 50) // Check against varchar(50)
            {
                throw new ArgumentOutOfRangeException(nameof(userInputTableNumberString), "Table number exceeds 50 characters.");
            }
            if (relativeImagePathToStore != null && relativeImagePathToStore.Length > 255) // Check against qr_code varchar(255)
            {
                throw new ArgumentOutOfRangeException(nameof(relativeImagePathToStore), "Image path exceeds 255 characters.");
            }

            string newUniqueId = Guid.NewGuid().ToString();
            if (newUniqueId.Length > 255) // Should not happen with standard GUID string, but a safeguard
            {
                newUniqueId = newUniqueId.Substring(0, 255);
            }


            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                
                var commandText = @"
                    INSERT INTO Tables (restaurant_id, qr_code, table_number, unique_id_UUID, CreatedDate)
                    OUTPUT INSERTED.id
                    VALUES (@RestaurantId, @RelativeImagePath, @UserInputTableNumber, @UniqueId, @CreatedDateString);";

                using (var command = new SqlCommand(commandText, connection))
                {
                    command.Parameters.AddWithValue("@RestaurantId", restaurantId);
                    command.Parameters.AddWithValue("@RelativeImagePath", (object)relativeImagePathToStore ?? DBNull.Value);
                    command.Parameters.AddWithValue("@UserInputTableNumber", userInputTableNumberString); // Pass as STRING
                    command.Parameters.AddWithValue("@UniqueId", (object)newUniqueId ?? DBNull.Value);
                    // Format DateTime.UtcNow to "yyyy-MM-dd" for nchar(10) column
                    command.Parameters.AddWithValue("@CreatedDateString", (object)DateTime.UtcNow.ToString(DateFormatForDb) ?? DBNull.Value);

                    var newId = (int?)await command.ExecuteScalarAsync();
                    if (newId.HasValue) return newId.Value;
                    throw new Exception("Failed to add table, no ID returned.");
                }
            }
        }

        public async Task<bool> TableNumberExistsAsync(int restaurantId, string userInputTableNumberString)
        {
            if (string.IsNullOrWhiteSpace(userInputTableNumberString)) return false; // Or consider throwing an ArgumentNullException

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                
                var commandText = "SELECT COUNT(1) FROM Tables WHERE restaurant_id = @RestaurantId AND table_number = @UserInputTableNumber;";
                using (var command = new SqlCommand(commandText, connection))
                {
                    command.Parameters.AddWithValue("@RestaurantId", restaurantId);
                    command.Parameters.AddWithValue("@UserInputTableNumber", userInputTableNumberString); // Compare as STRING
                    var count = (int)await command.ExecuteScalarAsync();
                    return count > 0;
                }
            }
        }

        public async Task<bool> DeleteTableAsync(int tableDbId, int restaurantId, string imagePathToDeleteOnServer, string webRootPath)
        {
            bool deletedFromDb = false;
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                
                var commandText = "DELETE FROM Tables WHERE id = @TableDbId AND restaurant_id = @RestaurantId;";
                using (var command = new SqlCommand(commandText, connection))
                {
                    command.Parameters.AddWithValue("@TableDbId", tableDbId);
                    command.Parameters.AddWithValue("@RestaurantId", restaurantId);
                    int rowsAffected = await command.ExecuteNonQueryAsync();
                    deletedFromDb = rowsAffected > 0;
                }
            }

            if (deletedFromDb && !string.IsNullOrEmpty(imagePathToDeleteOnServer) && !string.IsNullOrEmpty(webRootPath))
            {
                try
                {
                    string physicalPath = Path.Combine(webRootPath, imagePathToDeleteOnServer.TrimStart('/', '\\'));
                    if (File.Exists(physicalPath))
                    {
                        File.Delete(physicalPath);
                    }
                }
                catch (Exception ex)
                {
                   
                    Console.WriteLine($"Error deleting QR image file {imagePathToDeleteOnServer}: {ex.Message}");
                }
            }
            return deletedFromDb;
        }
    
    public async Task<bool> UpdateTableQrCodePathAsync(int tableDbId, string relativeImagePath)
        {
            if (string.IsNullOrWhiteSpace(relativeImagePath))
            {
                // If path is empty, maybe we want to set qr_code to NULL or just return false
                // For now, let's assume an empty path means an error or no update.
                return false;
            }
            if (relativeImagePath.Length > 255)
            {
                throw new ArgumentOutOfRangeException(nameof(relativeImagePath), "Image path exceeds 255 characters.");
            }

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var commandText = @"UPDATE Tables SET qr_code = @RelativeImagePath WHERE id = @TableDbId;";
                using (var command = new SqlCommand(commandText, connection))
                {
                    command.Parameters.AddWithValue("@RelativeImagePath", relativeImagePath);
                    command.Parameters.AddWithValue("@TableDbId", tableDbId);
                    int rowsAffected = await command.ExecuteNonQueryAsync();
                    return rowsAffected > 0;
                }
            }
        }

        
        public async Task<(int NewTableId, string GeneratedUniqueIdUUID)> AddTableAsync(int restaurantId, string userInputTableNumberString)
        {
            if (string.IsNullOrWhiteSpace(userInputTableNumberString))
            {
                throw new ArgumentNullException(nameof(userInputTableNumberString), "Table number cannot be empty.");
            }
            if (userInputTableNumberString.Length > 50)
            {
                throw new ArgumentOutOfRangeException(nameof(userInputTableNumberString), "Table number exceeds 50 characters.");
            }

            string newUniqueId = Guid.NewGuid().ToString();
            if (newUniqueId.Length > 255)
            {
                newUniqueId = newUniqueId.Substring(0, 255);
            }

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                
                var commandText = @"
                    INSERT INTO Tables (restaurant_id, table_number, unique_id_UUID, CreatedDate, qr_code) 
                                        -- qr_code is set to NULL by default if not included or explicitly set to NULL
                    OUTPUT INSERTED.id, INSERTED.unique_id_UUID 
                                        -- Also output the UUID we just inserted
                    VALUES (@RestaurantId, @UserInputTableNumber, @UniqueId, @CreatedDateString, NULL); 
                                        -- Insert NULL for qr_code initially
                                        -- The unique_id_UUID is inserted here.
                    ";

                using (var command = new SqlCommand(commandText, connection))
                {
                    command.Parameters.AddWithValue("@RestaurantId", restaurantId);
                    command.Parameters.AddWithValue("@UserInputTableNumber", userInputTableNumberString);
                    command.Parameters.AddWithValue("@UniqueId", newUniqueId); // Use the generated one
                    command.Parameters.AddWithValue("@CreatedDateString", (object)DateTime.UtcNow.ToString(DateFormatForDb) ?? DBNull.Value);

                    
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            int newId = reader.GetInt32(0); // First column in OUTPUT is id
                            string insertedUuid = reader.GetString(1); // Second column is unique_id_UUID
                            return (newId, insertedUuid);
                        }
                    }
                    throw new Exception("Failed to add table or retrieve output, no ID/UUID returned.");
                }
            }
        }
        
    }

}