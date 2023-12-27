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
    internal class UserEmployeeMapRepository
    {
        public bool AssignUserToEmployee(int employeeId, int userId)
        {
            string query = "INSERT INTO UserEmployeeMap (UserID, EmployeeID) VALUES (@UserID, @EmployeeID)";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@UserID", userId),
            new SqlParameter("@EmployeeID", employeeId)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public List<UserEmployeeMapModel> GetAllMappings()
        {
            List<UserEmployeeMapModel> mappings = new List<UserEmployeeMapModel>();
            string query = "SELECT UserID, EmployeeID FROM UserEmployeeMap";
            DataTable result = DatabaseHelper.ExecuteQuery(query);

            foreach (DataRow row in result.Rows)
            {
                mappings.Add(new UserEmployeeMapModel
                {
                    UserID = Convert.ToInt32(row["UserID"]),
                    EmployeeID = Convert.ToInt32(row["EmployeeID"])
                });
            }

            return mappings;
        }

        public bool IsUserAlreadyMapped(int userId)
        {
            string query = "SELECT COUNT(*) FROM UserEmployeeMap WHERE UserID = @UserID";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@UserID", userId)
            };

            int count = (int)DatabaseHelper.ExecuteScalar(query, parameters);
            return count > 0;
        }

        public bool AddMapping(UserEmployeeMapModel mapping)
        {
            string query = "INSERT INTO UserEmployeeMap (UserID, EmployeeID) VALUES (@UserID, @EmployeeID)";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@UserID", mapping.UserID),
            new SqlParameter("@EmployeeID", mapping.EmployeeID)
            };

            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public DataTable GetAllMappingsWithDetails()
        {
            string query = @"
            SELECT 
                uem.UserID, 
                uem.EmployeeID, 
                e.FirstName AS EmployeeName, 
                u.Username 
            FROM UserEmployeeMap uem
            JOIN Employees e ON uem.EmployeeID = e.EmployeeID
            JOIN Users u ON uem.UserID = u.UserID";

            return DatabaseHelper.ExecuteQuery(query);
        }

        public bool DeleteMapping(int userId, int employeeId)
        {
            string query = "DELETE FROM UserEmployeeMap WHERE UserID = @UserID AND EmployeeID = @EmployeeID";
            SqlParameter[] parameters = new SqlParameter[]
            {
                 new SqlParameter("@UserID", userId),
                 new SqlParameter("@EmployeeID", employeeId)
            };

            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

    }
}
