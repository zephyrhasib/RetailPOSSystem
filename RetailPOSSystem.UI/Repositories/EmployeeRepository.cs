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
    internal class EmployeeRepository
    {
        public List<EmployeeModel> GetAllEmployees()
        {
            List<EmployeeModel> employees = new List<EmployeeModel>();
            string query = "SELECT * FROM Employees";
            DataTable result = DatabaseHelper.ExecuteQuery(query);

            foreach (DataRow row in result.Rows)
            {
                employees.Add(ConvertDataRowToEmployeeModel(row));
            }

            return employees;
        }

        public bool AddEmployee(EmployeeModel employee)
        {
            string query = @"INSERT INTO Employees ( FirstName, LastName, Email, Phone, Address, 
                         Birthdate, NID, Gender, CurrentCity, HomeTown, Division, Salary, JoinDate, EmployeeType) 
                         VALUES ( @FirstName, @LastName, @Email, @Phone, @Address, 
                         @Birthdate, @NID, @Gender, @CurrentCity, @HomeTown, @Division, @Salary, @JoinDate, @EmployeeType)";
            SqlParameter[] parameters = GetEmployeeSqlParameters(employee);
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool UpdateEmployee(EmployeeModel employee)
        {
            string query = @"UPDATE Employees SET  FirstName = @FirstName, LastName = @LastName, 
                         Email = @Email, Phone = @Phone, Address = @Address, Birthdate = @Birthdate, NID = @NID, 
                         Gender = @Gender, CurrentCity = @CurrentCity, HomeTown = @HomeTown, Division = @Division, 
                         Salary = @Salary, JoinDate = @JoinDate, EmployeeType = @EmployeeType WHERE EmployeeID = @EmployeeID";
            SqlParameter[] parameters = GetEmployeeSqlParameters(employee);
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool DeleteEmployee(int employeeId)
        {
            string query = "DELETE FROM Employees WHERE EmployeeID = @EmployeeID";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@EmployeeID", employeeId)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public List<EmployeeModel> SearchEmployeesByName(string name)
        {
            List<EmployeeModel> employees = new List<EmployeeModel>();
            string query = "SELECT * FROM Employees WHERE FirstName LIKE @Name OR LastName LIKE @Name";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@Name", "%" + name + "%")
            };

            DataTable result = DatabaseHelper.ExecuteQuery(query, parameters);

            foreach (DataRow row in result.Rows)
            {
                employees.Add(ConvertDataRowToEmployeeModel(row));
            }

            return employees;
        }

        private EmployeeModel ConvertDataRowToEmployeeModel(DataRow row)
        {
            return new EmployeeModel
            {
                EmployeeID = Convert.ToInt32(row["EmployeeID"]),
              
                FirstName = row["FirstName"].ToString(),
                LastName = row["LastName"].ToString(),
                Email = row["Email"].ToString(),
                Phone = row["Phone"].ToString(),
                Address = row["Address"].ToString(),
                Birthdate = Convert.ToDateTime(row["Birthdate"]),
                NID = row["NID"].ToString(),
                Gender = row["Gender"].ToString(),
                CurrentCity = row["CurrentCity"].ToString(),
                HomeTown = row["HomeTown"].ToString(),
                Division = row["Division"].ToString(),
                Salary = Convert.ToDecimal(row["Salary"]),
                JoinDate = Convert.ToDateTime(row["JoinDate"]),
                EmployeeType = row["EmployeeType"].ToString()
            };
        }

        private SqlParameter[] GetEmployeeSqlParameters(EmployeeModel employee)
        {
            return new SqlParameter[]
            {
            new SqlParameter("@EmployeeID", employee.EmployeeID),
            
            new SqlParameter("@FirstName", employee.FirstName),
            new SqlParameter("@LastName", employee.LastName),
            new SqlParameter("@Email", employee.Email),
            new SqlParameter("@Phone", employee.Phone),
            new SqlParameter("@Address", employee.Address ?? (object)DBNull.Value),
            new SqlParameter("@Birthdate", employee.Birthdate),
            new SqlParameter("@NID", employee.NID ?? (object)DBNull.Value),
            new SqlParameter("@Gender", employee.Gender ?? (object)DBNull.Value),
            new SqlParameter("@CurrentCity", employee.CurrentCity ?? (object)DBNull.Value),
            new SqlParameter("@HomeTown", employee.HomeTown ?? (object)DBNull.Value),
            new SqlParameter("@Division", employee.Division ?? (object)DBNull.Value),
            new SqlParameter("@Salary", employee.Salary),
            new SqlParameter("@JoinDate", employee.JoinDate),
            new SqlParameter("@EmployeeType", employee.EmployeeType ?? (object)DBNull.Value)
            };
        }

        public List<EmployeeModel> SearchEmployees(string searchQuery)
        {
            List<EmployeeModel> employees = new List<EmployeeModel>();

            // Assuming EmployeeType and JoinDate are part of your EmployeeModel
            string query = @"SELECT * FROM Employees 
                     WHERE CAST(EmployeeID AS VARCHAR) LIKE @SearchQuery 
                     OR FirstName LIKE @SearchQuery 
                     OR LastName LIKE @SearchQuery 
                     OR Phone LIKE @SearchQuery 
                     OR EmployeeType LIKE @SearchQuery
                     OR CONVERT(VARCHAR, JoinDate, 101) LIKE @SearchQuery";

            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@SearchQuery", $"%{searchQuery}%")
            };

            DataTable result = DatabaseHelper.ExecuteQuery(query, parameters);

            foreach (DataRow row in result.Rows)
            {
                employees.Add(ConvertDataRowToEmployeeModel(row));
            }

            return employees;
        }

        public EmployeeModel GetEmployeeById(int employeeId)
        {
            EmployeeModel employee = null;
            string query = "SELECT * FROM Employees WHERE EmployeeID = @EmployeeID";

            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@EmployeeID", employeeId)
            };

            DataTable result = DatabaseHelper.ExecuteQuery(query, parameters);

            if (result.Rows.Count > 0)
            {
                DataRow row = result.Rows[0];
                employee = ConvertDataRowToEmployeeModel(row);
            }

            return employee;
        }

    }
}
