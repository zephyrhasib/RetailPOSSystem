using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetailPOSSystem.UI.Models
{
    internal class SaleModel
    {
        public int SaleID { get; set; }
        public int CustomerID { get; set; }
        public int EmployeeID { get; set; }
        public decimal TotalSaleAmount { get; set; }
        public DateTime SaleDate { get; set; }
        
        public int PaymentMethodID { get; set; }
    }
}
