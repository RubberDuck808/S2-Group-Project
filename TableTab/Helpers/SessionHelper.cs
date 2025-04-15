// Helpers/SessionHelper.cs (or SessionExtensions.cs)

using Microsoft.AspNetCore.Http; // Still needed for ISession
using System.Text;             // Required for Encoding
using System.Text.Json;        // Required for JsonSerializer

namespace Helpers // Or your appropriate namespace (e.g., TableTab.Helpers)
{
    public static class SessionHelper // Keeping conventional name
    {
        /// <summary>
        /// Stores an object in the session after serializing it to JSON and converting to bytes.
        /// </summary>
        /// <typeparam name="T">The type of the object to store.</typeparam>
        /// <param name="session">The ISession instance.</param>
        /// <param name="key">The key to store the object under.</param>
        /// <param name="value">The object to store.</param>
        public static void Set<T>(this ISession session, string key, T value)
        {
            // 1. Serialize the object to a JSON string.
            string jsonString = JsonSerializer.Serialize(value);

            // 2. Convert the JSON string to a byte array using UTF-8 encoding.
            byte[] bytes = Encoding.UTF8.GetBytes(jsonString);

            // 3. Use the core ISession.Set method.
            session.Set(key, bytes);
        }

        /// <summary>
        /// Retrieves an object from the session by converting the stored bytes back to a JSON string
        /// and deserializing it.
        /// </summary>
        /// <typeparam name="T">The type of the object to retrieve.</typeparam>
        /// <param name="session">The ISession instance.</param>
        /// <param name="key">The key of the object to retrieve.</param>
        /// <returns>The deserialized object, or default(T) if the key is not found or deserialization fails.</returns>
        public static T? Get<T>(this ISession session, string key)
        {
            // 1. Use the core ISession.TryGetValue method.
            if (session.TryGetValue(key, out byte[]? bytes) && bytes != null && bytes.Length > 0)
            {
                try
                {
                    // 2. Convert the byte array back to a JSON string using UTF-8 encoding.
                    string jsonString = Encoding.UTF8.GetString(bytes);

                    // 3. Deserialize the JSON string back to the specified type.
                    return JsonSerializer.Deserialize<T>(jsonString);
                }
                catch (JsonException ex)
                {
                    // Optional: Log the deserialization error
                    //_logger.LogError(ex, "Failed to deserialize session data for key {SessionKey}", key);
                    return default; // Return default if deserialization fails
                }
            }

            // Key not found or the stored value was null/empty
            return default;
        }
        
    }
}