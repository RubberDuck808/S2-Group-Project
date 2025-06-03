// Pages/QRCode.cshtml.cs
using IronBarCode;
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
        [StringLength(50, ErrorMessage = "Table number cannot exceed 50 characters.")] // Match DB constraint if any
        public string FormInputTableNumber { get; set; } // This binds to the form input for the table number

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
                ErrorMessage = $"Error loading the tables.";
               
            }
        }

        public async Task<IActionResult> OnPostAddTableAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadTablesAsync(); // Reload tables to maintain page state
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

                // 1. Define the data to be encoded in the QR code
                string siteBaseUrl = _configuration["AppSettings:SiteBaseUrl"] ?? "https://your-app.com"; // Get from appsettings.json
                string qrDataToEncode = $"{siteBaseUrl}/menu?restaurantId={_currentRestaurantId}&table={Uri.EscapeDataString(FormInputTableNumber)}";

                // 2. Generate QR Code object using IronBarcode
                GeneratedBarcode qrCodeObject = QRCodeWriter.CreateQrCode(qrDataToEncode, 250, QRCodeWriter.QrErrorCorrectionLevel.Medium);
                // qrCodeObject.AddAnnotationToQrCode($"Table: {FormInputTableNumber}"); // Optional: Add text below QR

                // 3. Define file path and name for the image
                string imagesDirectoryName = "images"; // Subfolder in wwwroot
                string webRootPath = _hostingEnvironment.WebRootPath; // Physical path to wwwroot
                string imagesDirectoryPath = Path.Combine(webRootPath, imagesDirectoryName);

                // Ensure the 'wwwroot/images' directory exists
                if (!Directory.Exists(imagesDirectoryPath))
                {
                    Directory.CreateDirectory(imagesDirectoryPath);
                }

                // Create a unique-ish filename to avoid collisions (and make it somewhat readable)
                string safeTableNumber = new string(FormInputTableNumber.Where(c => char.IsLetterOrDigit(c) || c == '-' || c == '_').ToArray());
                string fileName = $"QR_{_currentRestaurantId}_{safeTableNumber}_{Guid.NewGuid().ToString().Substring(0, 6)}.png";
                string physicalFilePath = Path.Combine(imagesDirectoryPath, fileName);

                // 4. Save the QR code as an image file
                qrCodeObject.SaveAsPng(physicalFilePath);

                // 5. Create the relative path to store in the database (e.g., /images/qr_table_5_guid.png)
                string relativeImagePathForDb = $"/{imagesDirectoryName}/{fileName}";

                if (relativeImagePathForDb.Length > 255) // Check against qr_code column's VARCHAR(255) limit
                {
                    ErrorMessage = "Generated image path is too long for database storage. Try a shorter table number.";
                    if (System.IO.File.Exists(physicalFilePath)) System.IO.File.Delete(physicalFilePath); // Clean up
                    await LoadTablesAsync();
                    return Page();
                }

                // 6. Save the table info (including user input table number and relative image path) to Database
                await _qrCodeDb.AddTableAsync(_currentRestaurantId, FormInputTableNumber, relativeImagePathForDb);
                SuccessMessage = $"Table '{FormInputTableNumber}' added successfully.";
            }
            catch (ArgumentOutOfRangeException ex) 
            {
                ErrorMessage = ex.Message;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error adding table: {ex.Message}";
                
            }

            return RedirectToPage(); // Clears form and reloads table list
        }

        public async Task<IActionResult> OnPostDeleteTableAsync(int tableDbId)
        {
            try
            {
               
                var tableToDelete = (await _qrCodeDb.GetTablesByRestaurantAsync(_currentRestaurantId))
                                    .FirstOrDefault(t => t.DbId == tableDbId);

                string imagePathOnServer = tableToDelete?.QrCodeImagePath;

                bool deleted = await _qrCodeDb.DeleteTableAsync(tableDbId, _currentRestaurantId, imagePathOnServer, _hostingEnvironment.WebRootPath);

                if (deleted)
                {
                    SuccessMessage = "Table deleted successfully.";
                }
                else
                {
                    ErrorMessage = "Could not delete table. It might have already been deleted or does not belong to this restaurant.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error deleting table: {ex.Message}";
               
            }
            return RedirectToPage();
        }
    }
}