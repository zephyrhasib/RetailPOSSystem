using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetailPOSSystem.UI.Models
{
    internal class EmployeeModel
    {
        public int EmployeeID { get; set; }
        public int UserID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set;}
        public string Phone { get; set; }
        public string Address { get; set; }
        public DateTime Birthdate { get; set; }
        public string NID { get; set; }
        public string Gender { get; set; }
        public string CurrentCity { get; set; }
        public string HomeTown { get; set; }
        public string Division { get; set; }
        public decimal Salary { get; set; }
        public DateTime JoinDate { get; set; }
        public string EmployeeType { get; set; }
    }
}
