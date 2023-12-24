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
        public void AddExpense(ExpenseModel expense)
        {
            string query = "INSERT INTO Expenses (ExpenseName, Amount, ExpenseDate, EmployeeID) VALUES (@ExpenseName, @Amount, @ExpenseDate, @EmployeeID)";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@ExpenseName", expense.ExpenseName),
            new SqlParameter("@Amount", expense.Amount),
            new SqlParameter("@ExpenseDate", expense.ExpenseDate),
            new SqlParameter("@EmployeeID", (expense.EmployeeID != 0) ? (object)expense.EmployeeID : DBNull.Value)
            };
            DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        // Search Expenses by EmployeeID
        public List<ExpenseModel> SearchExpensesByEmployeeID(int employeeId)
        {
            string query = "SELECT * FROM Expenses WHERE EmployeeID = @EmployeeID";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@EmployeeID", employeeId)
            };
            return ExecuteExpenseSearch(query, parameters);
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

        private List<ExpenseModel> ExecuteExpenseSearch(string query, SqlParameter[] parameters)
        {
            DataTable table = DatabaseHelper.ExecuteQuery(query, parameters);
            var expenses = new List<ExpenseModel>();

            foreach (DataRow row in table.Rows)
            {
                expenses.Add(new ExpenseModel
                {
                    ExpenseID = Convert.ToInt32(row["ExpenseID"]),
                    ExpenseName = row["ExpenseName"].ToString(),
                    Amount = Convert.ToDecimal(row["Amount"]),
                    ExpenseDate = Convert.ToDateTime(row["ExpenseDate"]),
                    EmployeeID = row.IsNull("EmployeeID") ? 0 : Convert.ToInt32(row["EmployeeID"])
                });
            }

            return expenses;
        }
    }
}
