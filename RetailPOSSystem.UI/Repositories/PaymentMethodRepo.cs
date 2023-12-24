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
    internal class PaymentMethodRepo
    {
        // Add a new Payment Method
        public void AddPaymentMethod(PaymentMethodModel method)
        {
            string query = "INSERT INTO PaymentMethods (MethodName) VALUES (@MethodName)";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@MethodName", method.MethodName)
            };
            DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        // Get a Payment Method by ID
        public PaymentMethodModel GetPaymentMethod(int id)
        {
            string query = "SELECT * FROM PaymentMethods WHERE PaymentMethodID = @PaymentMethodID";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@PaymentMethodID", id)
            };
            DataTable table = DatabaseHelper.ExecuteQuery(query, parameters);

            if (table.Rows.Count == 1)
            {
                return new PaymentMethodModel
                {
                    PaymentMethodID = Convert.ToInt32(table.Rows[0]["PaymentMethodID"]),
                    MethodName = table.Rows[0]["MethodName"].ToString()
                };
            }
            return null;
        }

        // Update a Payment Method
        public void UpdatePaymentMethod(PaymentMethodModel method)
        {
            string query = "UPDATE PaymentMethods SET MethodName = @MethodName WHERE PaymentMethodID = @PaymentMethodID";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@MethodName", method.MethodName),
            new SqlParameter("@PaymentMethodID", method.PaymentMethodID)
            };
            DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        // Delete a Payment Method
        public void DeletePaymentMethod(int id)
        {
            string query = "DELETE FROM PaymentMethods WHERE PaymentMethodID = @PaymentMethodID";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@PaymentMethodID", id)
            };
            DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        // Get all Payment Methods (for admin and manager)
        public List<PaymentMethodModel> GetAllPaymentMethods()
        {
            string query = "SELECT * FROM PaymentMethods";
            DataTable table = DatabaseHelper.ExecuteQuery(query);
            var methods = new List<PaymentMethodModel>();

            foreach (DataRow row in table.Rows)
            {
                methods.Add(new PaymentMethodModel
                {
                    PaymentMethodID = Convert.ToInt32(row["PaymentMethodID"]),
                    MethodName = row["MethodName"].ToString()
                });
            }
            return methods;
        }
    }
}
