using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MSSQL;
using TableTab.Models;

namespace TableTab.Pages
{
    public class ManagementStockModel : PageModel
    {
        private readonly CategoryItemQueryDb _categoryItemQueryDb;
        private readonly IConfiguration _configuration;
        //private readonly IWebHostEnvironment _hostingEnvironment;

        public ManagementStockModel(IConfiguration configuration)
        {
            _configuration = configuration;
            //_hostingEnvironment = hostingEnvironment;
            var connectionString = _configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string 'DefaultConnection' not found in configuration.");
            }
            _categoryItemQueryDb = new CategoryItemQueryDb(connectionString);
        }

        public List<CategoryItem> Categories { get; private set; }

        public async Task OnGetAsync()
        {
            Categories = await _categoryItemQueryDb.GetCategories();
        }
    }
}
