// Pages/QRCode.cshtml.cs
// using IronBarCode; // Remove this line
using QRCoder; // Add this line
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using MSSQL;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using TableTab.Models;
// If you need to draw on the image (e.g., for annotations not directly supported by QRCoder's basic output)
// you might consider adding System.Drawing.Common, but be aware of its cross-platform limitations.
// For simple PNG generation, QRCoder handles it.

namespace TableTab.Pages
{
    [Authorize(Roles = "Admin")]
    public class QRCodeModel : PageModel
    {
        private readonly QRCodeQueryDB _qrCodeDb;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _hostingEnvironment;

        // This should ideally come from user authentication/session
        private readonly int _currentRestaurantId = 1; // << --- IMPORTANT: Replace with actual logged-in restaurant ID

        public List<TableViewModel> TablesForDisplay { get; set; } = new List<TableViewModel>();

        [BindProperty]
        [Required(ErrorMessage = "Table number is required.")]
        [Display(Name = "Table Number / Identifier")]
        [StringLength(50, ErrorMessage = "Table number cannot exceed 50 characters.")]
        public string FormInputTableNumber { get; set; }

        [TempData]
        public string SuccessMessage { get; set; }
        [TempData]
        public string ErrorMessage { get; set; }

        public QRCodeModel(IConfiguration configuration, IWebHostEnvironment hostingEnvironment)
        {
            _configuration = configuration;
            _hostingEnvironment = hostingEnvironment;
            var connectionString = _configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string 'DefaultConnection' not found in configuration.");
            }
            _qrCodeDb = new QRCodeQueryDB(connectionString);
        }

        public async Task OnGetAsync(string searchTerm)
        {
            var allQRs = await _qrCodeDb.GetTablesByRestaurantAsync(_currentRestaurantId);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.ToLowerInvariant();
                TablesForDisplay = allQRs.Where(u =>
                    (u.UserInputTableNumber != null && u.UserInputTableNumber.ToLower().Contains(searchTerm))
                ).ToList();
            }
            else
            {
                await LoadTablesAsync();
            }
            
        }

        private async Task LoadTablesAsync()
        {
            try
            {
                TablesForDisplay = await _qrCodeDb.GetTablesByRestaurantAsync(_currentRestaurantId);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error loading the tables: {ex.Message}";
                // Log the exception (ex)
            }
        }

        public async Task<IActionResult> OnPostAddTableAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadTablesAsync();
                return Page();
            }

            try
            {
                if (await _qrCodeDb.TableNumberExistsAsync(_currentRestaurantId, FormInputTableNumber))
                {
                    ErrorMessage = $"Table number '{FormInputTableNumber}' already exists for this restaurant.";
                    await LoadTablesAsync();
                    return Page();
                }

                // Generate ONE UUID and use it consistently
                string newUniqueId = Guid.NewGuid().ToString();

                // 1. Define the data to be encoded in the QR code
                string siteBaseUrl = _configuration["AppSettings:SiteBaseUrl"] ?? "https://your-app.com";
                string qrDataToEncode = $"{siteBaseUrl}/?qr={newUniqueId}";

                // 2. Generate QR Code
                QRCodeGenerator qrGenerator = new QRCodeGenerator();
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrDataToEncode, QRCodeGenerator.ECCLevel.M);
                PngByteQRCode qrCode = new PngByteQRCode(qrCodeData);
                byte[] qrCodeAsPngBytes = qrCode.GetGraphic(20);

                // 3. Prepare file path
                string imagesDirectoryName = "images";
                string webRootPath = _hostingEnvironment.WebRootPath;
                string imagesDirectoryPath = Path.Combine(webRootPath, imagesDirectoryName);

                if (!Directory.Exists(imagesDirectoryPath))
                {
                    Directory.CreateDirectory(imagesDirectoryPath);
                }

                string safeTableNumber = new string(FormInputTableNumber.Where(c => char.IsLetterOrDigit(c) || c == '-' || c == '_').ToArray());
                string fileName = $"QR_{_currentRestaurantId}_{safeTableNumber}_{Guid.NewGuid().ToString().Substring(0, 6)}.png";
                string physicalFilePath = Path.Combine(imagesDirectoryPath, fileName);

                await System.IO.File.WriteAllBytesAsync(physicalFilePath, qrCodeAsPngBytes);

                string relativeImagePathForDb = $"/{imagesDirectoryName}/{fileName}";

                if (relativeImagePathForDb.Length > 255)
                {
                    ErrorMessage = "Generated image path is too long for database storage. Try a shorter table number.";
                    if (System.IO.File.Exists(physicalFilePath)) System.IO.File.Delete(physicalFilePath);
                    await LoadTablesAsync();
                    return Page();
                }

                // 4. Save to DB (pass the SAME UUID)
                await _qrCodeDb.AddTableAsync(_currentRestaurantId, FormInputTableNumber, relativeImagePathForDb, newUniqueId);

                SuccessMessage = $"Table '{FormInputTableNumber}' added successfully.";
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error adding table: {ex.Message}";
            }

            return RedirectToPage();
        }
        public async Task<IActionResult> OnPostDeleteTableAsync(int tableDbId)
        {
            try
            {
                var tableToDelete = (await _qrCodeDb.GetTablesByRestaurantAsync(_currentRestaurantId))
                                    .FirstOrDefault(t => t.DbId == tableDbId);

                // Check if table exists and get its image path before attempting DB delete
                string imagePathOnServer = null;
                if (tableToDelete != null)
                {
                    imagePathOnServer = tableToDelete.QrCodeImagePath;
                }
                else
                {
                    ErrorMessage = "Table not found or does not belong to this restaurant.";
                    return RedirectToPage();
                }


                bool deleted = await _qrCodeDb.DeleteTableAsync(tableDbId, _currentRestaurantId, imagePathOnServer, _hostingEnvironment.WebRootPath);

                if (deleted)
                {
                    SuccessMessage = "Table deleted successfully.";
                }
                else
                {
                    // The DeleteTableAsync method should ideally handle the file deletion logic
                    // and return false if DB deletion failed for reasons like not found.
                    ErrorMessage = "Could not delete table. It might have already been deleted or does not belong to this restaurant.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error deleting table: {ex.Message}";
                // Log the exception (ex)
            }
            return RedirectToPage();
        }
    }
}