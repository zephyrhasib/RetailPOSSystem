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
    internal class CustomerRepo
    {
        // Add a new Customer
        public void AddCustomer(CustomerModel customer)
        {
            string query = "INSERT INTO Customers (CustomerName, PhoneNumber, CustomerEmail, CustomerAddress) VALUES (@CustomerName, @PhoneNumber, @CustomerEmail, @CustomerAddress)";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@CustomerName", customer.CustomerName),
            new SqlParameter("@PhoneNumber", customer.PhoneNumber),
            new SqlParameter("@CustomerEmail", customer.CustomerEmail),
            new SqlParameter("@CustomerAddress", customer.CustomerAddress)
            };
            DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        // Delete a Customer
        public void DeleteCustomer(int id)
        {
            string query = "DELETE FROM Customers WHERE CustomerID = @CustomerID";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@CustomerID", id)
            };
            DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        // Search Customers by PhoneNumber
        public List<CustomerModel> SearchCustomersByPhoneNumber(string phoneNumber)
        {
            string query = "SELECT * FROM Customers WHERE PhoneNumber LIKE @PhoneNumber";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@PhoneNumber", $"%{phoneNumber}%")
            };
            return ExecuteCustomerSearch(query, parameters);
        }

        // Search Customers by Name
        public List<CustomerModel> SearchCustomersByName(string name)
        {
            string query = "SELECT * FROM Customers WHERE CustomerName LIKE @CustomerName";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@CustomerName", $"%{name}%")
            };
            return ExecuteCustomerSearch(query, parameters);
        }

        private List<CustomerModel> ExecuteCustomerSearch(string query, SqlParameter[] parameters)
        {
            DataTable table = DatabaseHelper.ExecuteQuery(query, parameters);
            var customers = new List<CustomerModel>();

            foreach (DataRow row in table.Rows)
            {
                customers.Add(new CustomerModel
                {
                    CustomerID = Convert.ToInt32(row["CustomerID"]),
                    CustomerName = row["CustomerName"].ToString(),
                    PhoneNumber = row["PhoneNumber"].ToString(),
                    CustomerEmail = row["CustomerEmail"].ToString(),
                    CustomerAddress = row["CustomerAddress"].ToString()
                });
            }

            return customers;
        }
    }
}
