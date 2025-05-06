using System.Collections.Generic;
using System.Threading.Tasks;
using TableTab.Models; 

namespace TableTab.Services
{
    public interface IQrCodeService
    {
        Task<List<TableViewModel>> GetTablesForRestaurantAsync(int restaurantId);

        Task<(bool Success, string Message, string FileName)> CreateTableAndQrCodeAsync(
            int restaurantId,
            string tableNumber,
            string siteBaseUrl,
            string webRootPath);

        Task<(bool Success, string Message)> DeleteTableAndQrCodeAsync(
            int tableDbId,
            int restaurantId,
            string webRootPath);
    }
}