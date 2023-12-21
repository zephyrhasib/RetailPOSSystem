using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetailPOSSystem.UI.Models
{
    internal class ExpenseModel
    {
        public int ExpenseID { get; set; }
        public string ExpenseName { get; set; }
        public decimal Amount { get; set; }
        public DateTime ExpenseDate { get; set; }
        public int EmployeeID { get; set; }
    }
}
