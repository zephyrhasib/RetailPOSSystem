using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetailPOSSystem.UI.Models
{
    internal class InventoryAdjustmentModel
    {
        public int InventoryAdjustmentID { get; set; }
        public int ProductID { get; set; }
        public int AdjustmentQuantity { get; set; }
        public string AdjustmentReason { get; set; }
        public DateTime AdjustmentDate { get; set; }
        public int EmployeeID { get; set; }

    }
}
