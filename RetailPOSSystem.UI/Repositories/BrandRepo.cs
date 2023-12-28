using RetailPOSSystem.UI.Helpers;
using RetailPOSSystem.UI.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetailPOSSystem.UI.Repositories
{
    internal class BrandRepo
    {
        
        public void AddBrand(BrandModel brand)
        {
            string query = "INSERT INTO Brands (BrandName, BrandDescription, BrandStatus) VALUES (@BrandName, @BrandDescription, @BrandStatus)";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@BrandName", brand.BrandName),
            new SqlParameter("@BrandDescription", brand.BrandDescription),
            new SqlParameter("@BrandStatus", brand.BrandStatus)
            };
            DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        
        public void UpdateBrand(BrandModel brand)
        {
            string query = "UPDATE Brands SET BrandName = @BrandName, BrandDescription = @BrandDescription, BrandStatus = @BrandStatus WHERE BrandID = @BrandID";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@BrandName", brand.BrandName),
            new SqlParameter("@BrandDescription", brand.BrandDescription),
            new SqlParameter("@BrandStatus", brand.BrandStatus),
            new SqlParameter("@BrandID", brand.BrandID)
            };
            DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        
        public void DeleteBrand(int id)
        {
            string query = "DELETE FROM Brands WHERE BrandID = @BrandID";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@BrandID", id)
            };
            DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        
        public List<BrandModel> SearchBrandsByBrandName(string brandName)
        {
            string query = "SELECT * FROM Brands WHERE BrandName LIKE @BrandName";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@BrandName", $"%{brandName}%")
            };
            DataTable table = DatabaseHelper.ExecuteQuery(query, parameters);
            var brands = new List<BrandModel>();

            foreach (DataRow row in table.Rows)
            {
                brands.Add(new BrandModel
                {
                    BrandID = Convert.ToInt32(row["BrandID"]),
                    BrandName = row["BrandName"].ToString(),
                    BrandDescription = row["BrandDescription"].ToString(),
                    BrandStatus = row["BrandStatus"].ToString()
                });
            }

            return brands;
        }

        public int GetTotalBrandCount()
        {
            string query = "SELECT COUNT(*) FROM Brands";
            return (int)DatabaseHelper.ExecuteScalar(query);
        }
    }
}
