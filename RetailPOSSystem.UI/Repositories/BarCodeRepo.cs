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
    internal class BarCodeRepo
    {
        // Add a new BarCode
        public void AddBarCode(BarCodeModel barCode)
        {
            string query = "INSERT INTO BarCodes (ProductID, BarCode) VALUES (@ProductID, @BarCode)";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@ProductID", barCode.ProductID),
            new SqlParameter("@BarCode", barCode.BarCode)
            };
            DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        // Update a BarCode
        public void UpdateBarCode(BarCodeModel barCode)
        {
            string query = "UPDATE BarCodes SET ProductID = @ProductID, BarCode = @BarCode WHERE BarCodeID = @BarCodeID";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@ProductID", barCode.ProductID),
            new SqlParameter("@BarCode", barCode.BarCode),
            new SqlParameter("@BarCodeID", barCode.BarCodeID)
            };
            DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        // Delete a BarCode
        public void DeleteBarCode(int id)
        {
            string query = "DELETE FROM BarCodes WHERE BarCodeID = @BarCodeID";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@BarCodeID", id)
            };
            DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        // Search BarCodes by ProductID
        public List<BarCodeModel> SearchBarCodesByProductID(int productId)
        {
            string query = "SELECT * FROM BarCodes WHERE ProductID = @ProductID";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@ProductID", productId)
            };
            return ExecuteBarCodeSearch(query, parameters);
        }

        // Search BarCodes by BarCode
        public List<BarCodeModel> SearchBarCodesByBarCode(string barCode)
        {
            string query = "SELECT * FROM BarCodes WHERE BarCode = @BarCode";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@BarCode", barCode)
            };
            return ExecuteBarCodeSearch(query, parameters);
        }

        private List<BarCodeModel> ExecuteBarCodeSearch(string query, SqlParameter[] parameters)
        {
            DataTable table = DatabaseHelper.ExecuteQuery(query, parameters);
            var barCodes = new List<BarCodeModel>();

            foreach (DataRow row in table.Rows)
            {
                barCodes.Add(new BarCodeModel
                {
                    BarCodeID = Convert.ToInt32(row["BarCodeID"]),
                    ProductID = Convert.ToInt32(row["ProductID"]),
                    BarCode = row["BarCode"].ToString()
                });
            }

            return barCodes;
        }
    }
}
