
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration; 
using Microsoft.AspNetCore.Hosting;    
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

using TableTab.Models;
using TableTab.Services; 
using System;
using System.Linq;

namespace TableTab.Pages
{
    public class QRCodeModel : PageModel
    {
        private readonly IQrCodeService _qrCodeService; 
        private readonly IConfiguration _configuration; 
        private readonly IWebHostEnvironment _hostingEnvironment; 

        private readonly int _currentRestaurantId = 1;

        public List<TableViewModel> TablesForDisplay { get; set; } = new List<TableViewModel>();

        [BindProperty]
        [Required(ErrorMessage = "Table number is required.")]
        [Display(Name = "Table Number / Identifier")]
        [StringLength(50, ErrorMessage = "Table number cannot exceed 50 characters.")]
        public string FormInputTableNumber { get; set; }

        [TempData] public string SuccessMessage { get; set; }
        [TempData] public string ErrorMessage { get; set; }

        public QRCodeModel(IQrCodeService qrCodeService, IConfiguration configuration, IWebHostEnvironment hostingEnvironment)
        {
            _qrCodeService = qrCodeService;
            _configuration = configuration;
            _hostingEnvironment = hostingEnvironment;
        }

        public async Task OnGetAsync()
        {
            await LoadTablesAsync();
        }

        private async Task LoadTablesAsync()
        {
            try
            {
                TablesForDisplay = await _qrCodeService.GetTablesForRestaurantAsync(_currentRestaurantId);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error loading tables: {ex.Message}";
                
            }
        }

        public async Task<IActionResult> OnPostAddTableAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadTablesAsync();
                return Page();
            }

            string siteBaseUrl = _configuration["AppSettings:SiteBaseUrl"] ?? "https://your-app.com";
            string webRootPath = _hostingEnvironment.WebRootPath;

            var result = await _qrCodeService.CreateTableAndQrCodeAsync(
                _currentRestaurantId,
                FormInputTableNumber,
                siteBaseUrl,
                webRootPath);

            if (result.Success)
            {
                SuccessMessage = result.Message;
            }
            else
            {
                ErrorMessage = result.Message;
            }

        
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteTableAsync(int tableDbId)
        {
            string webRootPath = _hostingEnvironment.WebRootPath;
            var result = await _qrCodeService.DeleteTableAndQrCodeAsync(
                tableDbId,
                _currentRestaurantId,
                webRootPath);

            if (result.Success)
            {
                SuccessMessage = result.Message;
            }
            else
            {
                ErrorMessage = result.Message;
            }

            return RedirectToPage();
        }
    }
}