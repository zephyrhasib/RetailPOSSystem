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
    internal class ProductRepository
    {
        
         private ProductModel ConvertDataRowToProductModel(DataRow row)
            {
            return new ProductModel
            {
                ProductID = Convert.ToInt32(row["ProductID"]),
                
                ProductName = row["ProductName"].ToString(),
                ProductDescription = row["ProductDescription"].ToString(),
                Price = Convert.ToDecimal(row["Price"]),
                StockQuantity = Convert.ToInt32(row["StockQuantity"])
            };
         }

        
        private SqlParameter[] GetProductSqlParameters(ProductModel product)
        {
            return new SqlParameter[]
            {
           
            new SqlParameter("@ProductName", product.ProductName ?? (object)DBNull.Value),
            new SqlParameter("@ProductDescription", product.ProductDescription ?? (object)DBNull.Value),
            new SqlParameter("@Price", product.Price),
            new SqlParameter("@StockQuantity", product.StockQuantity)
            };
        }

        // Add (Create) a Product
        

        // Get (Read) a Product by ID
        public ProductModel GetProduct(int id)
        {
            string query = "SELECT * FROM Products WHERE ProductID = @ProductID";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@ProductID", id)
            };
            DataTable table = DatabaseHelper.ExecuteQuery(query, parameters);

            if (table.Rows.Count == 1)
            {
                return ConvertDataRowToProductModel(table.Rows[0]);
            }
            return null;
        }

        // Update a Product
        public bool UpdateProduct(ProductModel product)
        {
            string query = "UPDATE Products SET  ProductName = @ProductName, ProductDescription = @ProductDescription, Price = @Price, StockQuantity = @StockQuantity WHERE ProductID = @ProductID";
            SqlParameter[] parameters = GetProductSqlParameters(product).Concat(new SqlParameter[] { new SqlParameter("@ProductID", product.ProductID) }).ToArray();
            int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
            return rowsAffected > 0; 
        }


        // Delete a Product
        public bool DeleteProduct(int productId)
        {
            string query = "DELETE FROM Products WHERE ProductID = @ProductID";
            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@ProductID", productId)
            };
            int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
            return rowsAffected > 0; 
        }



        
        public List<ProductModel> SearchProductsByProductName(string productName)
        {
            string query = "SELECT * FROM Products WHERE ProductName LIKE @ProductName";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@ProductName", $"%{productName}%")
            };
            DataTable table = DatabaseHelper.ExecuteQuery(query, parameters);

            var products = new List<ProductModel>();
            foreach (DataRow row in table.Rows)
            {
                products.Add(ConvertDataRowToProductModel(row));
            }

            return products;
        }

        public DataTable GetBasicProductInfo()
        {
            string query = "SELECT ProductID, ProductName, ProductDescription, Price, StockQuantity FROM Products";
            return DatabaseHelper.ExecuteQuery(query);
        }

        public DataTable SearchProductsByName(string productName)
        {
            string query = "SELECT ProductID, ProductName, ProductDescription, Price, StockQuantity FROM Products WHERE ProductName LIKE @ProductName";
            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@ProductName", $"%{productName}%")
            };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        public bool AddProduct(ProductModel product)
        {
            string query = "INSERT INTO Products (ProductName, ProductDescription, Price, StockQuantity) VALUES (@ProductName, @ProductDescription, @Price, @StockQuantity)";
            SqlParameter[] parameters = GetProductSqlParameters(product);
            int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
            return rowsAffected > 0; 
        }

        public List<ProductViewModel> GetAllProducts()
        {
            List<ProductViewModel> products = new List<ProductViewModel>();
            string query = "SELECT * FROM ProductDetailsView"; 

            DataTable result = DatabaseHelper.ExecuteQuery(query);

            foreach (DataRow row in result.Rows)
            {
                var product = new ProductViewModel
                {
                    ProductID = Convert.ToInt32(row["ProductID"]),
                    ProductName = row["ProductName"].ToString(),
                    Price = Convert.ToDecimal(row["Price"]),
                    StockQuantity = Convert.ToInt32(row["StockQuantity"]),
                    BrandName = row["BrandName"].ToString(),
                    CategoryName = row["CategoryName"].ToString(),
                    BarCode = row["BarCode"].ToString()
                };
                products.Add(product);
            }

            return products;
        }

        public int GetTotalProductCount()
        {
            string query = "SELECT COUNT(*) FROM Products";
            return Convert.ToInt32(DatabaseHelper.ExecuteScalar(query));
        }
    }
}
