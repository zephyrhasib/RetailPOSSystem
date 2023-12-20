using RetailPOSSystem.UI.Models;
using RetailPOSSystem.UI.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetailPOSSystem.UI.Controllers
{
    internal class UserController
    {
        private AuthenticationService authService;

        public UserController()
        {
            authService = new AuthenticationService();
        }

        public UserModel Login(string username, string password)
        {
            // Authenticate the user
            UserModel user = authService.Authenticate(username, password);

            // If authentication is successful, return the user object
            if (user != null)
            {
                return user;
            }

            // If authentication fails, return null or handle it as required
            return null;
        }

        // You can add additional methods related to user operations here
        // For example, methods for user registration, updating user info, etc.
    }
}
