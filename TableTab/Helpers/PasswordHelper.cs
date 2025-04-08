namespace TableTab.Helpers
{
    public static class PasswordHelper
    {
        public static string HashPassword(string plainPassword)
        {
            return BCrypt.Net.BCrypt.HashPassword(plainPassword, workFactor: 11);
        }

        public static bool VerifyPassword(string plainPassword, string storedHash)
        {
            try
            {
                // Handle null or empty hash defensively
                if (string.IsNullOrEmpty(storedHash)) return false;
                return BCrypt.Net.BCrypt.Verify(plainPassword, storedHash);
            }
            catch (BCrypt.Net.SaltParseException) { return false; }
            catch (Exception) { return false; } // Catch other potential issues during verify
        }
    }
}

