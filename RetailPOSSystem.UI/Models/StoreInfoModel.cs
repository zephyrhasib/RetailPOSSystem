using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetailPOSSystem.UI.Models
{
    internal class StoreInfoModel
    {
        public int StoreID { get; set; }
        public string StoreName { get; set; }
        public string StoreAddress { get; set; }
        public string ContactNumber { get; set; }
        public string Email { get; set; }
        public string AdditionalInfo { get; set; }
    }
}
