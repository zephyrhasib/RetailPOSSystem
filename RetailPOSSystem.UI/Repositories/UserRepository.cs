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
    internal class UserRepository
    {
        public UserModel GetUserByUsername(string username)
        {
            UserModel user = null;

            // SQL query to retrieve the user
            string query = "SELECT UserId, Username, Password, Role FROM Users WHERE Username = @username";

            // Set up the SQL command parameters
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@username", SqlDbType.VarChar) { Value = username }
            };

            // Execute the query
            DataTable result = DatabaseHelper.ExecuteQuery(query, parameters);

            // If a user is found, create a new UserModel object from the data
            if (result.Rows.Count > 0)
            {
                DataRow row = result.Rows[0];
                user = new UserModel
                {
                    UserID = Convert.ToInt32(row["UserId"]),
                    Username = row["Username"].ToString(),
                    Password = row["Password"].ToString(), // Note: Password should be hashed
                    Role = row["Role"].ToString()
                };
            }

            return user;
        }

        public bool CreateUser(UserModel user)
        {
            string query = "INSERT INTO Users (Username, Password, Role) VALUES (@Username, @Password, @Role)";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@Username", SqlDbType.VarChar) { Value = user.Username },
            new SqlParameter("@Password", SqlDbType.VarChar) { Value = user.Password }, // Should be hashed
            new SqlParameter("@Role", SqlDbType.VarChar) { Value = user.Role }
            };

            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool UpdateUser(UserModel user)
        {
            string query = "UPDATE Users SET Username = @Username, Password = @Password, Role = @Role WHERE UserID = @UserID";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@Username", SqlDbType.VarChar) { Value = user.Username },
            new SqlParameter("@Password", SqlDbType.VarChar) { Value = user.Password }, // Should be hashed
            new SqlParameter("@Role", SqlDbType.VarChar) { Value = user.Role },
            new SqlParameter("@UserId", SqlDbType.Int) { Value = user.UserID }
            };

            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        // Delete a user
        public bool DeleteUser(int userId)
        {
            string query = "DELETE FROM Users WHERE UserID = @UserID";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@UserID", SqlDbType.Int) { Value = userId }
            };

            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }
    }
}
