using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MSSQL
{
    public class WhitelabelRepository
    {
        private readonly string _connectionString;

        public WhitelabelRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<WhitelabelSettings?> GetByRestaurantAsync(int restaurantId)
        {
            const string query = @"
                SELECT * FROM WhitelabelSettings
                WHERE RestaurantId = @RestaurantId AND IsActive = 1";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@RestaurantId", restaurantId);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new WhitelabelSettings
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    RestaurantId = reader.GetInt32(reader.GetOrdinal("RestaurantId")),
                    CompanyName = reader["CompanyName"]?.ToString() ?? "",
                    PrimaryColor = reader["PrimaryColor"]?.ToString() ?? "#000000",
                    SecondaryColor = reader["SecondaryColor"]?.ToString() ?? "#ffffff",
                    LogoUrl = reader["LogoUrl"]?.ToString(),
                    FaviconUrl = reader["FaviconUrl"]?.ToString(),
                    CustomCss = reader["CustomCss"]?.ToString(),
                    CustomJs = reader["CustomJs"]?.ToString(),
                    HeaderHtml = reader["HeaderHtml"]?.ToString(),
                    FooterHtml = reader["FooterHtml"]?.ToString(),
                    Theme = reader["Theme"]?.ToString(),
                    FontFamily = reader["FontFamily"]?.ToString(),
                    CustomMetaTags = reader["CustomMetaTags"]?.ToString(),
                    CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                    UpdatedAt = reader.GetDateTime(reader.GetOrdinal("UpdatedAt")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
                };
            }

            return null;
        }


        public async Task SaveAsync(WhitelabelSettings settings)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            
            var checkCmd = new SqlCommand("SELECT COUNT(*) FROM WhitelabelSettings WHERE RestaurantId = @RestaurantId AND IsActive = 1", connection);
            checkCmd.Parameters.AddWithValue("@RestaurantId", settings.RestaurantId);

            var exists = (int)await checkCmd.ExecuteScalarAsync() > 0;

            if (exists)
            {
                // UPDATE
                var updateCmd = new SqlCommand(@"
                    UPDATE WhitelabelSettings
                    SET CompanyName = @CompanyName,
                        PrimaryColor = @PrimaryColor,
                        SecondaryColor = @SecondaryColor,
                        LogoUrl = @LogoUrl,
                        FaviconUrl = @FaviconUrl,
                        CustomCss = @CustomCss,
                        CustomJs = @CustomJs,
                        HeaderHtml = @HeaderHtml,
                        FooterHtml = @FooterHtml,
                        Theme = @Theme,
                        FontFamily = @FontFamily,
                        CustomMetaTags = @CustomMetaTags,
                        UpdatedAt = @UpdatedAt
                    WHERE RestaurantId = @RestaurantId AND IsActive = 1", connection);

                updateCmd.Parameters.AddWithValue("@RestaurantId", settings.RestaurantId);
                updateCmd.Parameters.AddWithValue("@CompanyName", settings.CompanyName ?? (object)DBNull.Value);
                updateCmd.Parameters.AddWithValue("@PrimaryColor", settings.PrimaryColor ?? "#000000");
                updateCmd.Parameters.AddWithValue("@SecondaryColor", settings.SecondaryColor ?? "#ffffff");
                updateCmd.Parameters.AddWithValue("@LogoUrl", settings.LogoUrl ?? (object)DBNull.Value);
                updateCmd.Parameters.AddWithValue("@FaviconUrl", settings.FaviconUrl ?? (object)DBNull.Value);
                updateCmd.Parameters.AddWithValue("@CustomCss", settings.CustomCss ?? (object)DBNull.Value);
                updateCmd.Parameters.AddWithValue("@CustomJs", settings.CustomJs ?? (object)DBNull.Value);
                updateCmd.Parameters.AddWithValue("@HeaderHtml", settings.HeaderHtml ?? (object)DBNull.Value);
                updateCmd.Parameters.AddWithValue("@FooterHtml", settings.FooterHtml ?? (object)DBNull.Value);
                updateCmd.Parameters.AddWithValue("@Theme", settings.Theme ?? (object)DBNull.Value);
                updateCmd.Parameters.AddWithValue("@FontFamily", settings.FontFamily ?? (object)DBNull.Value);
                updateCmd.Parameters.AddWithValue("@CustomMetaTags", settings.CustomMetaTags ?? (object)DBNull.Value);
                updateCmd.Parameters.AddWithValue("@UpdatedAt", settings.UpdatedAt);

                await updateCmd.ExecuteNonQueryAsync();
            }
            else
            {
                // INSERT
                var insertCmd = new SqlCommand(@"
                    INSERT INTO WhitelabelSettings
                    (RestaurantId, CompanyName, PrimaryColor, SecondaryColor, LogoUrl, FaviconUrl,
                     CustomCss, CustomJs, HeaderHtml, FooterHtml, Theme, FontFamily,
                     CustomMetaTags, CreatedAt, UpdatedAt, IsActive)
                    VALUES
                    (@RestaurantId, @CompanyName, @PrimaryColor, @SecondaryColor, @LogoUrl, @FaviconUrl,
                     @CustomCss, @CustomJs, @HeaderHtml, @FooterHtml, @Theme, @FontFamily,
                     @CustomMetaTags, @CreatedAt, @UpdatedAt, @IsActive)", connection);

                insertCmd.Parameters.AddWithValue("@RestaurantId", settings.RestaurantId);
                insertCmd.Parameters.AddWithValue("@CompanyName", settings.CompanyName ?? (object)DBNull.Value);
                insertCmd.Parameters.AddWithValue("@PrimaryColor", settings.PrimaryColor ?? "#000000");
                insertCmd.Parameters.AddWithValue("@SecondaryColor", settings.SecondaryColor ?? "#ffffff");
                insertCmd.Parameters.AddWithValue("@LogoUrl", settings.LogoUrl ?? (object)DBNull.Value);
                insertCmd.Parameters.AddWithValue("@FaviconUrl", settings.FaviconUrl ?? (object)DBNull.Value);
                insertCmd.Parameters.AddWithValue("@CustomCss", settings.CustomCss ?? (object)DBNull.Value);
                insertCmd.Parameters.AddWithValue("@CustomJs", settings.CustomJs ?? (object)DBNull.Value);
                insertCmd.Parameters.AddWithValue("@HeaderHtml", settings.HeaderHtml ?? (object)DBNull.Value);
                insertCmd.Parameters.AddWithValue("@FooterHtml", settings.FooterHtml ?? (object)DBNull.Value);
                insertCmd.Parameters.AddWithValue("@Theme", settings.Theme ?? (object)DBNull.Value);
                insertCmd.Parameters.AddWithValue("@FontFamily", settings.FontFamily ?? (object)DBNull.Value);
                insertCmd.Parameters.AddWithValue("@CustomMetaTags", settings.CustomMetaTags ?? (object)DBNull.Value);
                insertCmd.Parameters.AddWithValue("@CreatedAt", settings.CreatedAt);
                insertCmd.Parameters.AddWithValue("@UpdatedAt", settings.UpdatedAt);
                insertCmd.Parameters.AddWithValue("@IsActive", settings.IsActive);

                await insertCmd.ExecuteNonQueryAsync();
            }

            var updateRestaurantCmd = new SqlCommand(@"
                UPDATE Restaurants
                SET name = @CompanyName
                WHERE id = @RestaurantId", connection);

            updateRestaurantCmd.Parameters.AddWithValue("@CompanyName", settings.CompanyName ?? (object)DBNull.Value);
            updateRestaurantCmd.Parameters.AddWithValue("@RestaurantId", settings.RestaurantId);

            await updateRestaurantCmd.ExecuteNonQueryAsync();
        }
    }
}
