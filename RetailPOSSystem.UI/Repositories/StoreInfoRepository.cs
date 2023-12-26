using RetailPOSSystem.UI.Helpers;
using RetailPOSSystem.UI.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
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

        public bool UpdateStoreInfo(StoreInfoModel storeInfo)
        {
            string query = "UPDATE StoreInfo SET StoreName = @StoreName, StoreAddress = @StoreAddress, ContactNumber = @ContactNumber, Email = @Email, AdditionalInfo = @AdditionalInfo WHERE StoreID = @StoreID";

            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@StoreName", storeInfo.StoreName),
        new SqlParameter("@StoreAddress", storeInfo.StoreAddress),
        new SqlParameter("@ContactNumber", storeInfo.ContactNumber),
        new SqlParameter("@Email", storeInfo.Email),
        new SqlParameter("@AdditionalInfo", storeInfo.AdditionalInfo),
        new SqlParameter("@StoreID", storeInfo.StoreID) // Assuming StoreID is known
            };

            int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
            return rowsAffected > 0;
        }


    }
}
