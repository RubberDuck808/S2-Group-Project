

using Microsoft.AspNetCore.Http; 
using System.Text;            
using System.Text.Json;        

namespace Helpers 
{
    public static class SessionHelper 
    {
      
        public static void Set<T>(this ISession session, string key, T value)
        {
            //  Serialize the object to a JSON string.
            string jsonString = JsonSerializer.Serialize(value);

            // Convert the JSON string to a byte array using UTF-8 encoding.
            byte[] bytes = Encoding.UTF8.GetBytes(jsonString);

            //  Use the core ISession.Set method.
            session.Set(key, bytes);
        }

        public static T? Get<T>(this ISession session, string key)
        {
            //  Use the core ISession.TryGetValue method.
            if (session.TryGetValue(key, out byte[]? bytes) && bytes != null && bytes.Length > 0)
            {
                try
                {
                    //  Convert the byte array back to a JSON string using UTF-8 encoding.
                    string jsonString = Encoding.UTF8.GetString(bytes);

                    //  Deserialize the JSON string back to the specified type.
                    return JsonSerializer.Deserialize<T>(jsonString);
                }
                catch (JsonException ex)
                {
                   
                    return default; 
                }
            }

            // Key not found or the stored value was null/empty
            return default;
        }
        
    }
}