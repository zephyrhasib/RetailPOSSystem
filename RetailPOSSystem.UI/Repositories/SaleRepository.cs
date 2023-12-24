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
    internal class SaleRepository
    {
        // Convert DataRow to SaleModel
        private SaleModel ConvertDataRowToSaleModel(DataRow row)
        {
            return new SaleModel
            {
                SaleID = Convert.ToInt32(row["SaleID"]),
                CustomerID = row.IsNull("CustomerID") ? 0 : Convert.ToInt32(row["CustomerID"]),
                EmployeeID = Convert.ToInt32(row["EmployeeID"]),
                TotalSaleAmount = Convert.ToDecimal(row["TotalSaleAmount"]),
                SaleDate = Convert.ToDateTime(row["SaleDate"]),
                PaymentMethodID = Convert.ToInt32(row["PaymentMethodID"])
            };
        }

        // Create SQL parameters from SaleModel
        private SqlParameter[] GetSaleSqlParameters(SaleModel sale)
        {
            return new SqlParameter[]
            {
            new SqlParameter("@CustomerID", sale.CustomerID == 0 ? (object)DBNull.Value : sale.CustomerID),
            new SqlParameter("@EmployeeID", sale.EmployeeID),
            new SqlParameter("@TotalSaleAmount", sale.TotalSaleAmount),
            new SqlParameter("@PaymentMethodID", sale.PaymentMethodID)
            };
        }

        // Add (Create) a Sale
        public int AddSales(SaleModel sale)
        {
            string query = "INSERT INTO Sales (CustomerID, EmployeeID, TotalSaleAmount, PaymentMethodID, SaleDate) VALUES (@CustomerID, @EmployeeID, @TotalSaleAmount, @PaymentMethodID, GETDATE())";
            SqlParameter[] parameters = GetSaleSqlParameters(sale);
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        public int AddSale(SaleModel sale)
        {
            // The SQL query now includes 'GETDATE()' for the SaleDate column
            string query = "INSERT INTO Sales (CustomerID, EmployeeID, PaymentMethodID, SaleDate) VALUES (@CustomerID, @EmployeeID, @PaymentMethodID, GETDATE()); SELECT SCOPE_IDENTITY();";

            // Initialize SQL parameters
            SqlParameter[] parameters = {
            new SqlParameter("@CustomerID", sale.CustomerID),
            new SqlParameter("@EmployeeID", sale.EmployeeID),
            new SqlParameter("@PaymentMethodID", sale.PaymentMethodID)
            };

            // Execute the query and return the new SaleID
            object result = DatabaseHelper.ExecuteScalar(query, parameters);
            return Convert.ToInt32(result);
        }

        // Get (Read) a Sale by ID
        public SaleModel GetSale(int id)
        {
            string query = "SELECT * FROM Sales WHERE SaleID = @SaleID";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@SaleID", id)
            };
            DataTable table = DatabaseHelper.ExecuteQuery(query, parameters);

            if (table.Rows.Count == 1)
            {
                return ConvertDataRowToSaleModel(table.Rows[0]);
            }
            return null;
        }

        // Update a Sale
        public int UpdateSale(SaleModel sale)
        {
            string query = "UPDATE Sales SET CustomerID = @CustomerID, EmployeeID = @EmployeeID, TotalSaleAmount = @TotalSaleAmount, PaymentMethodID = @PaymentMethodID WHERE SaleID = @SaleID";
            SqlParameter[] parameters = GetSaleSqlParameters(sale).Concat(new SqlParameter[] { new SqlParameter("@SaleID", sale.SaleID) }).ToArray();
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        // Delete a Sale
        public int DeleteSale(int id)
        {
            string query = "DELETE FROM Sales WHERE SaleID = @SaleID";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@SaleID", id)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        // Get All Sales for Admin/Manager View
        public List<SaleModel> GetAllSales()
        {
            string query = "SELECT * FROM Sales";
            DataTable table = DatabaseHelper.ExecuteQuery(query);

            var sales = new List<SaleModel>();
            foreach (DataRow row in table.Rows)
            {
                sales.Add(ConvertDataRowToSaleModel(row));
            }

            return sales;
        }

        // Get Sales by EmployeeID - for Cashier's View
        public List<SaleModel> GetSalesByEmployeeID(int employeeId)
        {
            string query = "SELECT * FROM Sales WHERE EmployeeID = @EmployeeID";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@EmployeeID", employeeId)
            };
            DataTable table = DatabaseHelper.ExecuteQuery(query, parameters);

            var sales = new List<SaleModel>();
            foreach (DataRow row in table.Rows)
            {
                sales.Add(ConvertDataRowToSaleModel(row));
            }

            return sales;
        }
    }
}
