using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TableTab.Models;
using MSSQL;
using Stripe.Climate;
using Microsoft.Identity.Client;
namespace Services
{
    public class SaveOrderService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly OrderDB _orderDB;

        public SaveOrderService(IHttpContextAccessor httpContextAccessor,OrderDB order)
        {
            _httpContextAccessor = httpContextAccessor;
            _orderDB = order;
        }

        public async void SaveOrder(TableTab.Models.Order order)
        {
            await _orderDB.InsertOrderWithDetailsAsync(order);
        }
        public async Task<TableTab.Models.Order?> GetOrder(Guid id)
        {
            TableTab.Models.Order? order = await _orderDB.GetOrderByIdAsync(id);
            return order;
        }
        public async Task<Dictionary<string, int>> GetTimesAsync(int id)
        {
            Dictionary<string, int> time = await _orderDB.GetTimes(id);
            return time;
        }
        public async Task<Dictionary<string, int>> GetSoldItems(int id)
        {
            Dictionary<string,int> items = await _orderDB.GetSoldItems(id);
            return items;
        }
        public async Task<Dictionary<string, int>> GetUserRoles()
        {
            Dictionary<string,int> roles = await _orderDB.GetUserRoles();
            return roles;
        }
        public async Task<double> GetTotalRevenue()
        {
            double revenue = await _orderDB.GetTotalRevenueAsync();
            return revenue;
        }
    }
}
