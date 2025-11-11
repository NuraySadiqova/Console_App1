using System.Text.RegularExpressions;

namespace Console_App1.Helpers
{
    public static class ValidationHelper
    {
        public static bool IsValidName(string name)
        {
            return Regex.IsMatch(name, @"^[A-Z][a-zA-Z]{2,}$");
        }

        public static bool IsValidClassName(string name)
        {
            return Regex.IsMatch(name, @"^[A-Z]{2}\d{3}$");
        }
    }
}

