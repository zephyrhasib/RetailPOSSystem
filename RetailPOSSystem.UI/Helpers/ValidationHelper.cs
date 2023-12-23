using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetailPOSSystem.UI.Helpers
{
    internal class ValidationHelper
    {
        // Validates the username
        public static bool IsValidUsername(string username)
        {
            // Implement your username validation logic here
            // For example, check if it's not null or empty and meets your criteria for a valid username
            return !string.IsNullOrWhiteSpace(username);
        }

        // Validates the password
        public static bool IsValidPassword(string password)
        {
            // Implement your password validation logic here
            // For example, check if it's not null or empty and meets your criteria for a valid password
            return !string.IsNullOrWhiteSpace(password);
        }

        // Checks if a string is not null or empty
        public static bool IsValidString(string input)
        {
            return !string.IsNullOrWhiteSpace(input);
        }

        // Checks if a string can be converted to an integer
        public static bool IsValidInt(string input)
        {
            return int.TryParse(input, out _);
        }

        // Checks if a string can be converted to a decimal
        public static bool IsValidDecimal(string input)
        {
            return decimal.TryParse(input, out _);
        }
    }
}
