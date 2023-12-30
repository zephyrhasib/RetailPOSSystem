using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetailPOSSystem.UI.Helpers
{
    internal static class DataAccess
    {
        public static string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\Hasib\\Desktop\\Development\\RetailPOSSystem\\RetailPOSSystem.UI\\RetailPOSDB.mdf;Integrated Security=True";

        public static DataTable GetData(string query, out string error)
        {
            error = string.Empty;
            DataTable dataTable = new DataTable();
            DataSet dataSet = new DataSet();

            try
            {
                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand(query, connection))
                using (var adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(dataSet);
                    dataTable = dataSet.Tables[0];
                }
                return dataTable;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return null;
            }
        }

        public static void ExecuteData(string query, out string error)
        {
            error = string.Empty;

            try
            {
                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand(query, connection))
                {
                    connection.Open(); // Explicitly open the connection
                    command.ExecuteNonQuery(); // Execute the non-query command
                }
            }
            catch (Exception ex)
            {
                error = ex.Message; // Capture and return the error message
            }
        }


    }
}
