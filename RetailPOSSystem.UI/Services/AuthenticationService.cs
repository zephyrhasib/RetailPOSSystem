using RetailPOSSystem.UI.Helpers;
using RetailPOSSystem.UI.Models;
using RetailPOSSystem.UI.Repositories;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetailPOSSystem.UI.Services
{
    internal class AuthenticationService
    {
        private readonly UserRepository userRepository;

        public AuthenticationService()
        {
            userRepository = new UserRepository();
        }

        public UserModel Authenticate(string username, string password)
        {
            UserModel user = null;
            // Assuming the first name is stored in a column named 'FirstName' in the 'Employees' table
            string query = @"
                               SELECT u.Username, u.Role, e.FirstName
                               FROM Users u
                               JOIN UserEmployeeMap m ON u.UserID = m.UserID
                               JOIN Employees e ON m.EmployeeID = e.EmployeeID
                               WHERE u.Username = @Username AND u.Password = @Password";
            // Use hashed passwords

            var parameters = new SqlParameter[]
            {
            new SqlParameter("@Username", username),
            new SqlParameter("@Password", password) // Ensure secure handling of passwords
            };

            DataTable result = DatabaseHelper.ExecuteQuery(query, parameters);

            if (result.Rows.Count > 0)
            {
                DataRow row = result.Rows[0];
                user = new UserModel
                {
                    // Assuming these properties exist in your UserModel
                    Username = row["Username"].ToString(),
                    Role = row["Role"].ToString(),
                    Name = row["FirstName"].ToString() // Fetching the first name
                };
            }

            return user;
        }

        // You can add additional methods related to authentication here,
        // such as token generation, password hashing, etc.
    }
}
