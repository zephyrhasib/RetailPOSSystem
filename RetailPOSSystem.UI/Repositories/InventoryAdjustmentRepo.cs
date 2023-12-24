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
    internal class InventoryAdjustmentRepo
    {
        // Convert DataRow to InventoryAdjustmentModel
        private InventoryAdjustmentModel ConvertDataRowToInventoryAdjustmentModel(DataRow row)
        {
            return new InventoryAdjustmentModel
            {
                InventoryAdjustmentID = Convert.ToInt32(row["InventoryAdjustmentID"]),
                ProductID = Convert.ToInt32(row["ProductID"]),
                AdjustmentQuantity = Convert.ToInt32(row["AdjustmentQuantity"]),
                AdjustmentReason = row["AdjustmentReason"].ToString(),
                AdjustmentDate = Convert.ToDateTime(row["AdjustmentDate"]),
                EmployeeID = Convert.ToInt32(row["EmployeeID"])
            };
        }

        // Create SQL parameters from InventoryAdjustmentModel
        private SqlParameter[] GetInventoryAdjustmentSqlParameters(InventoryAdjustmentModel adjustment)
        {
            return new SqlParameter[]
            {
            new SqlParameter("@InventoryAdjustmentID", adjustment.InventoryAdjustmentID),
            new SqlParameter("@ProductID", adjustment.ProductID),
            new SqlParameter("@AdjustmentQuantity", adjustment.AdjustmentQuantity),
            new SqlParameter("@AdjustmentReason", adjustment.AdjustmentReason ?? (object)DBNull.Value),
            new SqlParameter("@AdjustmentDate", adjustment.AdjustmentDate),
            new SqlParameter("@EmployeeID", adjustment.EmployeeID)
            };
        }

        // Add (Create) an Inventory Adjustment
        public int AddInventoryAdjustment(InventoryAdjustmentModel adjustment)
        {
            string query = "INSERT INTO InventoryAdjustments (ProductID, AdjustmentQuantity, AdjustmentReason, AdjustmentDate, EmployeeID) VALUES (@ProductID, @AdjustmentQuantity, @AdjustmentReason, @AdjustmentDate, @EmployeeID)";
            SqlParameter[] parameters = GetInventoryAdjustmentSqlParameters(adjustment);
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        // Get (Read) an Inventory Adjustment by ID
        public InventoryAdjustmentModel GetInventoryAdjustment(int id)
        {
            string query = "SELECT * FROM InventoryAdjustments WHERE InventoryAdjustmentID = @InventoryAdjustmentID";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@InventoryAdjustmentID", id)
            };
            DataTable table = DatabaseHelper.ExecuteQuery(query, parameters);

            if (table.Rows.Count == 1)
            {
                return ConvertDataRowToInventoryAdjustmentModel(table.Rows[0]);
            }
            return null;
        }

        // Update an Inventory Adjustment
        public int UpdateInventoryAdjustment(InventoryAdjustmentModel adjustment)
        {
            string query = "UPDATE InventoryAdjustments SET ProductID = @ProductID, AdjustmentQuantity = @AdjustmentQuantity, AdjustmentReason = @AdjustmentReason, AdjustmentDate = @AdjustmentDate, EmployeeID = @EmployeeID WHERE InventoryAdjustmentID = @InventoryAdjustmentID";
            SqlParameter[] parameters = GetInventoryAdjustmentSqlParameters(adjustment);
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        // Delete an Inventory Adjustment
        public int DeleteInventoryAdjustment(int id)
        {
            string query = "DELETE FROM InventoryAdjustments WHERE InventoryAdjustmentID = @InventoryAdjustmentID";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@InventoryAdjustmentID", id)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        // Search (Get All) Inventory Adjustments by ProductID
        public List<InventoryAdjustmentModel> SearchInventoryAdjustmentsByProductID(int productId)
        {
            string query = "SELECT * FROM InventoryAdjustments WHERE ProductID = @ProductID";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@ProductID", productId)
            };
            DataTable table = DatabaseHelper.ExecuteQuery(query, parameters);

            var adjustments = new List<InventoryAdjustmentModel>();
            foreach (DataRow row in table.Rows)
            {
                adjustments.Add(ConvertDataRowToInventoryAdjustmentModel(row));
            }

            return adjustments;
        }
    }
}
