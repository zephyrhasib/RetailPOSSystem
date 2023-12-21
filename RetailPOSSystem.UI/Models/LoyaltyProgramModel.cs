using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetailPOSSystem.UI.Models
{
    internal class LoyaltyProgramModel
    {
        public int LoyaltyID { get; set; }
        public int CustomerID { get; set; }
        public int PointsEarned { get; set; }
        public int PointsRedeemed { get; set; }
        public int CurrentBalance { get; set; }
    }
}
