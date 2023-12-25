using RetailPOSSystem.UI.Helpers;
using RetailPOSSystem.UI.Models;
using RetailPOSSystem.UI.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RetailPOSSystem.UI.Forms.AdminPanelUserController
{
    public partial class EditProductForm : Form
    {
        private int ProductId; // Made this non-read-only for setting in the constructor

        public EditProductForm(int productId)
        {
            InitializeComponent();
            ProductId = productId; // Set the ProductId
            this.Load += EditProductForm_Load; // Attach the load event
        }

        private void EditProductForm_Load(object sender, EventArgs e)
        {
            ProductRepository repo = new ProductRepository();
            ProductModel product = repo.GetProduct(ProductId);

            if (product != null)
            {
                txtProductName.Text = product.ProductName;
                txtProductDescription.Text = product.ProductDescription;
                txtPrice.Text = product.Price.ToString();
                txtStockQuantity.Text = product.StockQuantity.ToString();
            }
            else
            {
                MessageBox.Show("Error loading product details.");
                this.Close(); // Close the form if product details cannot be loaded
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (!ValidationHelper.IsValidString(txtProductName.Text) ||
                !ValidationHelper.IsValidString(txtProductDescription.Text) ||
                !ValidationHelper.IsValidDecimal(txtPrice.Text) ||
                !ValidationHelper.IsValidInt(txtStockQuantity.Text))
            {
                MessageBox.Show("Please enter valid product details.");
                return;
            }

            // Update product logic
            ProductModel productToUpdate = new ProductModel
            {
                ProductID = this.ProductId, // Set from constructor
                ProductName = txtProductName.Text,
                ProductDescription = txtProductDescription.Text,
                Price = Convert.ToDecimal(txtPrice.Text),
                StockQuantity = Convert.ToInt32(txtStockQuantity.Text)
            };

            ProductRepository repo = new ProductRepository();
            if (repo.UpdateProduct(productToUpdate))
            {
                MessageBox.Show("Product updated successfully.");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Error updating product.");
            }
        }
    }
}
