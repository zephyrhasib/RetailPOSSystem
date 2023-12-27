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
            
            UserModel user = authService.Authenticate(username, password);

            
            if (user != null)
            {
                return user;
            }

           
            return null;
        }

       
    }
}
