using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Models;
using MSSQL;
using System.Text.Json;
using System.Threading.Tasks;

namespace TableTab.Services
{
    public class WhitelabelService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly WhitelabelRepository _repository;
        private readonly ILogger<WhitelabelService> _logger;

        public WhitelabelService(
            IHttpContextAccessor httpContextAccessor,
            WhitelabelRepository repository,
            ILogger<WhitelabelService> logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _repository = repository;
            _logger = logger;
        }

        public async Task<WhitelabelSettings> GetThemeByRestaurantIdAsync(int restaurantId)
        {
            try
            {
                var dbTheme = await _repository.GetByRestaurantAsync(restaurantId);
                return dbTheme ?? GetDefaultTheme();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve theme for restaurant ID {RestaurantId}", restaurantId);
                return GetDefaultTheme();
            }
        }

        public async Task SaveThemeAsync(WhitelabelSettings settings)
        {
            try
            {
                settings.CreatedAt = DateTime.UtcNow;
                settings.UpdatedAt = DateTime.UtcNow;
                settings.IsActive = true;

                await _repository.SaveAsync(settings);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to save theme for restaurant ID {RestaurantId}", settings.RestaurantId);
            }
        }

        private WhitelabelSettings GetDefaultTheme()
        {
            return new WhitelabelSettings
            {
                PrimaryColor = "#9C2D2F",
                SecondaryColor = "#ab844b",
                CompanyName = "Default"
            };
        }
    }
}
