using RetailPOSSystem.UI.Models;
using RetailPOSSystem.UI.Repositories;
using System;
using System.Collections.Generic;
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
            // Retrieve the user from the database
            UserModel user = userRepository.GetUserByUsername(username);

            // Check if user exists and the password is correct
            // Note: In a real application, compare hashed passwords
            if (user != null && user.Password == password)
            {
                return user;
            }

            // Return null if authentication fails
            return null;
        }

        // You can add additional methods related to authentication here,
        // such as token generation, password hashing, etc.
    }
}
