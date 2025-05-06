// Services/QrCodeService.cs
using Microsoft.AspNetCore.Hosting; // Not directly needed if webRootPath is passed
using Microsoft.Extensions.Configuration; // For SiteBaseUrl which is passed in
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using IronBarCode;
using MSSQL; // Your DAL namespace
using TableTab.Models; // Your ViewModel namespace

namespace TableTab.Services
{
    public class QrCodeService : IQrCodeService
    {
        private readonly QRCodeQueryDB _qrCodeDb;
        // IConfiguration can be removed if SiteBaseUrl is always passed in and never resolved here
        // private readonly IConfiguration _configuration; 

        public QrCodeService(QRCodeQueryDB qrCodeDb /*, IConfiguration configuration */)
        {
            _qrCodeDb = qrCodeDb;
            // _configuration = configuration;
        }

        public async Task<List<TableViewModel>> GetTablesForRestaurantAsync(int restaurantId)
        {
            return await _qrCodeDb.GetTablesByRestaurantAsync(restaurantId);
        }

        public async Task<(bool Success, string Message, string FileName)> CreateTableAndQrCodeAsync(
            int restaurantId,
            string tableNumber,     // The user-friendly table number like "1", "A5", etc.
            string siteBaseUrl,     // e.g., "https://localhost:7263"
            string webRootPath)     // Physical path to wwwroot
        {
            string generatedUuidForQr = null;
            int newTableDbId = 0;

            try
            {
                if (await _qrCodeDb.TableNumberExistsAsync(restaurantId, tableNumber))
                {
                    return (false, $"Table number '{tableNumber}' already exists for this restaurant.", null);
                }

                // 1. Add table record to DB. This method now returns the DbId and the UUID.
                var (createdTableId, dbGeneratedUuid) = await _qrCodeDb.AddTableAsync(restaurantId, tableNumber);
                newTableDbId = createdTableId;
                generatedUuidForQr = dbGeneratedUuid; // This is the UUID generated and stored in the DB

                if (newTableDbId <= 0 || string.IsNullOrEmpty(generatedUuidForQr))
                {
                    return (false, "Failed to create table record or retrieve its UUID.", null);
                }

                // 2. Define the data to be encoded using the UUID from the database.
                //    URL structure will be: https://localhost:PORT/?qr=UUID_VALUE
                //    The page at siteBaseUrl (e.g., Index page) would need to handle the "?qr=" query parameter.
                string qrDataToEncode = $"{siteBaseUrl}/?qr={generatedUuidForQr}";
                // Example: "https://localhost:7263/?qr=696c6b2e-5c7b-45cb-a374-e494481f67d9"

                // 3. Generate QR Code object
                GeneratedBarcode qrCodeObject = QRCodeWriter.CreateQrCode(qrDataToEncode, 250, QRCodeWriter.QrErrorCorrectionLevel.Medium);

                // 4. Define file path and name
                string imagesDirectoryName = "images";
                string imagesDirectoryPath = Path.Combine(webRootPath, imagesDirectoryName);

                if (!Directory.Exists(imagesDirectoryPath))
                {
                    Directory.CreateDirectory(imagesDirectoryPath);
                }

                string safeTableNumber = new string(tableNumber.Where(c => char.IsLetterOrDigit(c) || c == '-' || c == '_').ToArray());
                string fileName = $"QR_{restaurantId}_{safeTableNumber}_{generatedUuidForQr.Substring(0, 8)}.png";
                string physicalFilePath = Path.Combine(imagesDirectoryPath, fileName);

                // 5. Save QR code image
                qrCodeObject.SaveAsPng(physicalFilePath);

                // 6. Create relative path for DB
                string relativeImagePathForDb = $"/{imagesDirectoryName}/{fileName}";

                if (relativeImagePathForDb.Length > 255)
                {
                    await _qrCodeDb.DeleteTableAsync(newTableDbId, restaurantId, null, webRootPath);
                    if (File.Exists(physicalFilePath)) File.Delete(physicalFilePath);
                    return (false, "Generated image path is too long. Table creation rolled back.", null);
                }

                // 7. Update the table record with the QR code image path
                bool updateSuccess = await _qrCodeDb.UpdateTableQrCodePathAsync(newTableDbId, relativeImagePathForDb);
                if (!updateSuccess)
                {
                    if (File.Exists(physicalFilePath)) File.Delete(physicalFilePath);
                    await _qrCodeDb.DeleteTableAsync(newTableDbId, restaurantId, null, webRootPath);
                    return (false, "Failed to update table record with QR code path. Table creation rolled back.", null);
                }

                return (true, $"Table '{tableNumber}' added successfully. QR image saved as '{fileName}'. QR will point to: {qrDataToEncode}", fileName);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                return (false, ex.Message, null);
            }
            catch (Exception ex)
            {
                if (newTableDbId > 0) // If a record was partially created
                {
                    // Attempt cleanup
                    await _qrCodeDb.DeleteTableAsync(newTableDbId, restaurantId, null, webRootPath);
                }
                return (false, $"Error creating table or QR image: {ex.Message}", null);
            }
        }

        public async Task<(bool Success, string Message)> DeleteTableAndQrCodeAsync(
            int tableDbId,
            int restaurantId,
            string webRootPath)
        {
            try
            {
                var tables = await _qrCodeDb.GetTablesByRestaurantAsync(restaurantId);
                var tableToDelete = tables.FirstOrDefault(t => t.DbId == tableDbId);

                string imagePathOnServer = tableToDelete?.QrCodeImagePath;

                bool deleted = await _qrCodeDb.DeleteTableAsync(tableDbId, restaurantId, imagePathOnServer, webRootPath);

                if (deleted)
                {
                    return (true, "Table and its QR image (if any) deleted successfully.");
                }
                else
                {
                    return (false, "Could not delete table. It might have already been deleted or does not belong to this restaurant.");
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error deleting table: {ex.Message}");
            }
        }
    }
}