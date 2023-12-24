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
    internal class SaleLineItemRepository
    {
        // Convert DataRow to SaleLineItemModel
        private SaleLineItemModel ConvertDataRowToSaleLineItemModel(DataRow row)
        {
            return new SaleLineItemModel
            {
                SaleLineItemsID = Convert.ToInt32(row["SaleLineItemsID"]),
                SaleID = Convert.ToInt32(row["SaleID"]),
                ProductID = Convert.ToInt32(row["ProductID"]),
                QuantitySold = Convert.ToInt32(row["QuantitySold"]),
                PricePerUnit = Convert.ToDecimal(row["PricePerUnit"]),
                TotalPrice = Convert.ToDecimal(row["TotalPrice"])
            };
        }

        // Create SQL parameters from SaleLineItemModel
        private SqlParameter[] GetSaleLineItemSqlParameters(SaleLineItemModel item)
        {
            return new SqlParameter[]
            {
            new SqlParameter("@SaleID", item.SaleID),
            new SqlParameter("@ProductID", item.ProductID),
            new SqlParameter("@QuantitySold", item.QuantitySold),
            new SqlParameter("@PricePerUnit", item.PricePerUnit),
            new SqlParameter("@TotalPrice", item.TotalPrice)
            };
        }

        // Add (Create) a Sale Line Item
        public void AddSaleLineItem(SaleLineItemModel item)
        {
            string query = "INSERT INTO SaleLineItems (SaleID, ProductID, QuantitySold, PricePerUnit, TotalPrice) VALUES (@SaleID, @ProductID, @QuantitySold, @PricePerUnit, @TotalPrice)";

            // Initialize SQL parameters based on the properties of 'item'
            SqlParameter[] parameters = {
            new SqlParameter("@SaleID", item.SaleID),
            new SqlParameter("@ProductID", item.ProductID),
            new SqlParameter("@QuantitySold", item.QuantitySold),
            new SqlParameter("@PricePerUnit", item.PricePerUnit),
            new SqlParameter("@TotalPrice", item.TotalPrice)
        };

            DatabaseHelper.ExecuteNonQuery(query, parameters);
        }
        public int AddSaleLineItems(SaleLineItemModel item)
        {
            string query = "INSERT INTO SaleLineItems (SaleID, ProductID, QuantitySold, PricePerUnit, TotalPrice) VALUES (@SaleID, @ProductID, @QuantitySold, @PricePerUnit, @TotalPrice)";
            SqlParameter[] parameters = GetSaleLineItemSqlParameters(item);
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        // Get (Read) a Sale Line Item by ID
        public SaleLineItemModel GetSaleLineItem(int id)
        {
            string query = "SELECT * FROM SaleLineItems WHERE SaleLineItemsID = @SaleLineItemsID";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@SaleLineItemsID", id)
            };
            DataTable table = DatabaseHelper.ExecuteQuery(query, parameters);

            if (table.Rows.Count == 1)
            {
                return ConvertDataRowToSaleLineItemModel(table.Rows[0]);
            }
            return null;
        }

        // Update a Sale Line Item
        public int UpdateSaleLineItem(SaleLineItemModel item)
        {
            string query = "UPDATE SaleLineItems SET SaleID = @SaleID, ProductID = @ProductID, QuantitySold = @QuantitySold, PricePerUnit = @PricePerUnit, TotalPrice = @TotalPrice WHERE SaleLineItemsID = @SaleLineItemsID";
            SqlParameter[] parameters = GetSaleLineItemSqlParameters(item).Concat(new SqlParameter[] { new SqlParameter("@SaleLineItemsID", item.SaleLineItemsID) }).ToArray();
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        // Delete a Sale Line Item
        public int DeleteSaleLineItem(int id)
        {
            string query = "DELETE FROM SaleLineItems WHERE SaleLineItemsID = @SaleLineItemsID";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@SaleLineItemsID", id)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        // Get All Sale Line Items for Admin/Manager View
        public List<SaleLineItemModel> GetAllSaleLineItems()
        {
            string query = "SELECT * FROM SaleLineItems";
            DataTable table = DatabaseHelper.ExecuteQuery(query);

            var items = new List<SaleLineItemModel>();
            foreach (DataRow row in table.Rows)
            {
                items.Add(ConvertDataRowToSaleLineItemModel(row));
            }

            return items;
        }
    }
}
