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
    internal class ExpenseRepo
    {
        // Add a new Expense
        public bool AddExpense(ExpenseModel expense)
        {
            string query = "INSERT INTO Expenses (ExpenseName, Amount, ExpenseDate) VALUES (@ExpenseName, @Amount, @ExpenseDate)";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@ExpenseName", expense.ExpenseName),
            new SqlParameter("@Amount", expense.Amount),
            new SqlParameter("@ExpenseDate", expense.ExpenseDate),
            };
            int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
            return rowsAffected > 0;
        }

        // Get All Expenses
        public List<ExpenseModel> GetAllExpenses()
        {
            string query = "SELECT * FROM Expenses";
            DataTable table = DatabaseHelper.ExecuteQuery(query);
            return ConvertDataTableToExpenseList(table);
        }

        // Update an Expense
        public bool UpdateExpense(ExpenseModel expense)
        {
            string query = "UPDATE Expenses SET ExpenseName = @ExpenseName, Amount = @Amount, ExpenseDate = @ExpenseDate WHERE ExpenseID = @ExpenseID";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@ExpenseName", expense.ExpenseName),
            new SqlParameter("@Amount", expense.Amount),
            new SqlParameter("@ExpenseDate", expense.ExpenseDate),
            new SqlParameter("@ExpenseID", expense.ExpenseID)
            };
            int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
            return rowsAffected > 0;
        }

        // Delete an Expense
        public bool DeleteExpense(int expenseID)
        {
            string query = "DELETE FROM Expenses WHERE ExpenseID = @ExpenseID";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@ExpenseID", expenseID)
            };
            int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
            return rowsAffected > 0;
        }

        // Search Expenses by ExpenseName
        public List<ExpenseModel> SearchExpensesByExpenseName(string expenseName)
        {
            string query = "SELECT * FROM Expenses WHERE ExpenseName LIKE @ExpenseName";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@ExpenseName", $"%{expenseName}%")
            };
            return ExecuteExpenseSearch(query, parameters);
        }

        // Search Expenses by Specific Date
        public List<ExpenseModel> SearchExpensesByDate(DateTime expenseDate)
        {
            string query = "SELECT * FROM Expenses WHERE ExpenseDate = @ExpenseDate";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@ExpenseDate", expenseDate)
            };
            return ExecuteExpenseSearch(query, parameters);
        }

        // Execute Expense Search (helper method)
        private List<ExpenseModel> ExecuteExpenseSearch(string query, SqlParameter[] parameters)
        {
            DataTable table = DatabaseHelper.ExecuteQuery(query, parameters);
            return ConvertDataTableToExpenseList(table);
        }

        // Convert DataTable to Expense List (helper method)
        private List<ExpenseModel> ConvertDataTableToExpenseList(DataTable table)
        {
            var expenses = new List<ExpenseModel>();
            foreach (DataRow row in table.Rows)
            {
                expenses.Add(new ExpenseModel
                {
                    ExpenseID = Convert.ToInt32(row["ExpenseID"]),
                    ExpenseName = row["ExpenseName"].ToString(),
                    Amount = Convert.ToDecimal(row["Amount"]),
                    ExpenseDate = Convert.ToDateTime(row["ExpenseDate"]),
                });
            }
            return expenses;
        }

        public ExpenseModel GetExpense(int expenseId)
        {
            string query = "SELECT * FROM Expenses WHERE ExpenseID = @ExpenseID";
            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@ExpenseID", expenseId)
            };
            DataTable table = DatabaseHelper.ExecuteQuery(query, parameters);

            if (table.Rows.Count > 0)
            {
                DataRow row = table.Rows[0];
                return new ExpenseModel
                {
                    ExpenseID = Convert.ToInt32(row["ExpenseID"]),
                    ExpenseName = row["ExpenseName"].ToString(),
                    Amount = Convert.ToDecimal(row["Amount"]),
                    ExpenseDate = Convert.ToDateTime(row["ExpenseDate"]),
                    // Populate other fields if necessary
                };
            }
            return null; // Or throw an exception if preferred
        }
    }
}
