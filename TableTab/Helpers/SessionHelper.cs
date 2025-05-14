using Microsoft.AspNetCore.Http;
using System.Text;
using System.Text.Json;
using System.Diagnostics; // For Debug.WriteLine or use a logger

namespace Helpers
{
    public static class SessionHelper
    {
        public static void Set<T>(this ISession session, string key, T value)
        {
            string jsonString = JsonSerializer.Serialize(value);
            // --- DEBUGGING ---
            // Console.WriteLine($"SessionHelper.Set: Key='{key}', Type='{typeof(T).FullName}', JSON='{jsonString}'");
            // Or use a proper logger if available
            // --- END DEBUGGING ---
            byte[] bytes = Encoding.UTF8.GetBytes(jsonString);
            session.Set(key, bytes);
        }

        public static T? Get<T>(this ISession session, string key)
        {
            if (session.TryGetValue(key, out byte[]? bytes) && bytes != null && bytes.Length > 0)
            {
                string jsonString = Encoding.UTF8.GetString(bytes);

                // --- CRITICAL DEBUGGING ---
                // Log this jsonString or inspect it with a breakpoint
                // For example, using Console.WriteLine (visible in Output window if running in VS, or console if kestrel)
                // Or use a proper ILogger if you can inject one or pass it.
                Console.WriteLine($"SessionHelper.Get: Attempting to deserialize Key='{key}' into Type='{typeof(T).FullName}'. JSON='{jsonString}'");
                // --- END CRITICAL DEBUGGING ---

                try
                {
                    return JsonSerializer.Deserialize<T>(jsonString);
                }
                catch (JsonException ex)
                {
                    // Log the exception details too!
                    Console.WriteLine($"SessionHelper.Get: JSON Deserialization FAILED for Key='{key}', Type='{typeof(T).FullName}'. Error: {ex.Message}. JSON was: {jsonString}");
                    // If you have a logger: _logger.LogError(ex, "JSON Deserialization FAILED for Key={Key}, Type={Type}. JSON was: {Json}", key, typeof(T).FullName, jsonString);
                    return default;
                }
            }
            return default;
        }
    }
}