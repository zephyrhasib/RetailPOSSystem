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
    public partial class AddProductForm : Form
    {
        public AddProductForm()
        {
            InitializeComponent();
        }

        private void AddProductForm_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validate product name and description
            if (!ValidationHelper.IsValidString(txtProductName.Text) || !ValidationHelper.IsValidString(txtProductDescription.Text))
            {
                MessageBox.Show("Please enter valid product name and description.");
                return;
            }

            // Validate and parse price and stock quantity
            if (!ValidationHelper.IsValidDecimal(txtPrice.Text) || !ValidationHelper.IsValidInt(txtStockQuantity.Text))
            {
                MessageBox.Show("Please enter a valid price and stock quantity.");
                return;
            }

            decimal price = Convert.ToDecimal(txtPrice.Text);
            int stockQuantity = Convert.ToInt32(txtStockQuantity.Text);

            // Create a new ProductModel instance
            ProductModel newProduct = new ProductModel
            {
                ProductName = txtProductName.Text,
                ProductDescription = txtProductDescription.Text,
                Price = price,
                StockQuantity = stockQuantity
            };

            // Add product to database
            ProductRepository repo = new ProductRepository();
            if (repo.AddProduct(newProduct))
            {
                MessageBox.Show("Product added successfully.");
                this.DialogResult = DialogResult.OK; // Indicate success
                this.Close(); // Close the form
            }
            else
            {
                MessageBox.Show("Error adding product.");
            }
        }
    }
}
