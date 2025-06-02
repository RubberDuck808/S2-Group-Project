using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;


namespace TableTab.Services
{
    public class WhitelabelService
    {
        private const string SessionKey = "WhitelabelSettings";
        private readonly IHttpContextAccessor _httpContextAccessor;

        public WhitelabelService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public WhitelabelSettings GetTheme()
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session == null || !session.TryGetValue(SessionKey, out var data))
            {
                return new WhitelabelSettings
                {
                    PrimaryColor = "#9C2D2F",
                    //PrimaryHover = "#7e2527",
                    SecondaryColor = "#ab844b",
                    //SecondaryHover = "#8f6a36",
                    //LogoUrl = "/images/logo.svg",
                    //FaviconUrl = "/favicon.ico"
                };
            }

            var json = System.Text.Encoding.UTF8.GetString(data);
            return JsonSerializer.Deserialize<WhitelabelSettings>(json)!;
        }

        public void SaveTheme(WhitelabelSettings settings)
        {
            var json = JsonSerializer.Serialize(settings);
            var bytes = System.Text.Encoding.UTF8.GetBytes(json);
            _httpContextAccessor.HttpContext?.Session.Set(SessionKey, bytes);
        }
    }
}
