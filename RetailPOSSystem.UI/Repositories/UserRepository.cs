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

        public List<UserModel> GetAllUsers()
        {
            List<UserModel> users = new List<UserModel>();

            // SQL query to retrieve all users
            string query = "SELECT UserId, Username, Password, Role FROM Users";

            // Execute the query
            DataTable result = DatabaseHelper.ExecuteQuery(query);

            // Iterate through the result set and create UserModel objects
            foreach (DataRow row in result.Rows)
            {
                UserModel user = new UserModel
                {
                    UserID = Convert.ToInt32(row["UserId"]),
                    Username = row["Username"].ToString(),
                    Password = row["Password"].ToString(), // Note: Password should ideally not be exposed
                    Role = row["Role"].ToString()
                };
                users.Add(user);
            }

            return users;
        }

        public List<UserModel> SearchUsers(string query)
        {
            string sqlQuery = "SELECT * FROM Users WHERE " +
                              "CAST(UserID AS VARCHAR) LIKE @query OR " +
                              "Username LIKE @query OR " +
                              "Role LIKE @query";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@query", $"%{query}%")
            };

            DataTable table = DatabaseHelper.ExecuteQuery(sqlQuery, parameters);
            return ConvertDataTableToUserList(table);
        }

        // Method to convert DataTable to List<UserModel>
        private List<UserModel> ConvertDataTableToUserList(DataTable table)
        {
            var users = new List<UserModel>();

            foreach (DataRow row in table.Rows)
            {
                var user = new UserModel
                {
                    UserID = Convert.ToInt32(row["UserId"]),
                    Username = row["Username"].ToString(),
                    Password = row["Password"].ToString(), // Note: Ensure security considerations for passwords
                    Role = row["Role"].ToString()
                };

                users.Add(user);
            }

            return users;
        }

        public UserModel GetUserById(int userId)
        {
            UserModel user = null;

            // SQL query to retrieve the user by UserID
            string query = "SELECT UserID, Username, Password, Role FROM Users WHERE UserID = @UserId";

            // Set up SQL command parameters
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@UserId", SqlDbType.Int) { Value = userId }
            };

            // Execute the query
            DataTable result = DatabaseHelper.ExecuteQuery(query, parameters);

            // If a user is found, create a UserModel object
            if (result.Rows.Count > 0)
            {
                DataRow row = result.Rows[0];
                user = new UserModel
                {
                    UserID = Convert.ToInt32(row["UserID"]),
                    Username = row["Username"].ToString(),
                    Password = row["Password"].ToString(), // Consider security for password handling
                    Role = row["Role"].ToString()
                };
            }

            return user;
        }
    }
}
