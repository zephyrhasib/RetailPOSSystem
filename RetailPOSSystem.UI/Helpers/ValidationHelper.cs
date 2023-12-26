using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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

        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                // Normalize the domain
                email = Regex.Replace(email, @"(@)(.+)$", DomainMapper,
                                      RegexOptions.None, TimeSpan.FromMilliseconds(200));

                // Domain Mapper function for IDN
                string DomainMapper(Match match)
                {
                    var idn = new IdnMapping();
                    var domainName = idn.GetAscii(match.Groups[2].Value);
                    return match.Groups[1].Value + domainName;
                }
            }
            catch (RegexMatchTimeoutException)
            {
                return false;
            }
            catch (ArgumentException)
            {
                return false;
            }

            try
            {
                return Regex.IsMatch(email,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                    RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(250));
            }
            catch (RegexMatchTimeoutException)
            {
                return false;
            }
        }
    }
}
