using RetailPOSSystem.UI.Helpers;
using RetailPOSSystem.UI.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetailPOSSystem.UI.Repositories
{
    internal class StoreInfoRepository
    {
        public StoreInfoModel GetStoreName()
        {
            StoreInfoModel storeInfo = null;
            string query = "SELECT TOP 1 StoreID, StoreName, StoreAddress, ContactNumber, Email, AdditionalInfo FROM StoreInfo";

            DataTable result = DatabaseHelper.ExecuteQuery(query);

            if (result.Rows.Count > 0)
            {
                DataRow row = result.Rows[0];
                storeInfo = new StoreInfoModel
                {
                    StoreID = Convert.ToInt32(row["StoreID"]),
                    StoreName = row["StoreName"].ToString(),
                    StoreAddress = row["StoreAddress"].ToString(),
                    ContactNumber = row["ContactNumber"].ToString(),
                    Email = row["Email"].ToString(),
                    AdditionalInfo = row["AdditionalInfo"].ToString()
                };
            }

            return storeInfo;
        }


    }
}
