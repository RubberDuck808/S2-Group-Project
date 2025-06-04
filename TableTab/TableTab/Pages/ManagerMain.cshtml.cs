using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Services;

namespace TableTab.Pages
{
    [Authorize(Roles = "Admin")]
    public class ManagerMainModel : PageModel
    {
        SaveOrderService _saveOrderService;
        Dictionary<string, int> _time;
        public ManagerMainModel(SaveOrderService saveOrderService) 
        {
            _saveOrderService = saveOrderService;
        }
        public async void OnGet()
        {
            _time = await _saveOrderService.GetTimesAsync(1);
        }
        public async Task<JsonResult> OnGetOrdersPerItem()
        {
            Dictionary<string, int> items = await _saveOrderService.GetSoldItems(1);
            var labels = items.Keys.ToArray();
            var values = items.Values.ToArray();

            return new JsonResult(new { labels, values });
        }

        public async Task<JsonResult> OnGetOrdersPerHourAsync()
        {
            var timeData = await _saveOrderService.GetTimesAsync(1); // 1 = restaurant ID
            var labels = timeData.Keys.OrderBy(k => k).ToArray();
            var values = labels.Select(label => timeData[label]).ToArray();

            return new JsonResult(new { labels, values });
        }

        public async Task<JsonResult> OnGetUserRoles()
        {
            Dictionary<string, int> roles = await _saveOrderService.GetUserRoles();
            var labels = roles.Keys.ToArray();
            var values = roles.Values.ToArray();

            return new JsonResult(new { labels, values });
        }
        public async Task<IActionResult> OnGetTotalRevenueAsync()
        {
            double totalRevenue = await _saveOrderService.GetTotalRevenue();


            return new JsonResult(new { revenue = totalRevenue });
        }
    }
}
