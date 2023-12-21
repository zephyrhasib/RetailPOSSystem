using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetailPOSSystem.UI.Models
{
    internal class SaleLineItemModel
    {
        public int SaleLineItemsID { get; set; }
        public int SaleID { get; set; }
        public int ProductID { get; set; }
        public int QuantitySold { get; set; }
        public decimal PricePerUnit { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
