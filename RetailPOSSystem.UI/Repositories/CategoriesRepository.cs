using RetailPOSSystem.UI.Helpers;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetailPOSSystem.UI.Repositories
{
    internal class CategoriesRepository
    {
        public DataTable GetAllCategories()
        {
            string query = "SELECT CategoryID, CategoryName, Description FROM Categories";
            return DatabaseHelper.ExecuteQuery(query);
        }

        
        public bool AddCategory(string categoryName, string description)
        {
            string query = "INSERT INTO Categories (CategoryName, Description) VALUES (@CategoryName, @Description)";
            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@CategoryName", categoryName),
        new SqlParameter("@Description", description)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        
        public bool UpdateCategory(int categoryId, string categoryName, string description)
        {
            string query = "UPDATE Categories SET CategoryName = @CategoryName, Description = @Description WHERE CategoryID = @CategoryID";
            SqlParameter[] parameters = new SqlParameter[]
            {
             new SqlParameter("@CategoryID", categoryId),
             new SqlParameter("@CategoryName", categoryName),
             new SqlParameter("@Description", description)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        
        public bool DeleteCategory(int categoryId)
        {
            string query = "DELETE FROM Categories WHERE CategoryID = @CategoryID";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@CategoryID", categoryId)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        
        public DataTable SearchCategoriesByName(string categoryName)
        {
            string query = "SELECT CategoryID, CategoryName, Description FROM Categories WHERE CategoryName LIKE @CategoryName";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@CategoryName", $"%{categoryName}%")

            };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        public int GetTotalCategoryCount()
        {
            string query = "SELECT COUNT(*) FROM Categories";
            return (int)DatabaseHelper.ExecuteScalar(query);
        }
    }
}
