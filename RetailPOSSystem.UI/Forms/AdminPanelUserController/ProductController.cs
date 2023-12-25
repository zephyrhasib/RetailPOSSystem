using Guna.UI2.WinForms;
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
    public partial class ProductController : UserControl
    {
        public ProductController()
        {
            InitializeComponent();
            AdjustCellSpacing();
        }

        private void AdjustCellSpacing()
        {
            int rowHeight = 30; // Adjust this as per your design
            int verticalPadding = 10; // Spacing between cells

            dgv2AdminProductTable.RowTemplate.Height = rowHeight + verticalPadding;
            dgv2AdminProductTable.BackgroundColor = this.BackColor; // Set the DataGridView's background color to match the form's background

            // Set padding for each cell
            foreach (DataGridViewColumn col in dgv2AdminProductTable.Columns)
            {
                col.DefaultCellStyle.Padding = new Padding(0, verticalPadding / 2, 0, verticalPadding / 2);
            }
        }
        private void ProductController_Load(object sender, EventArgs e)
        {
            LoadProductsData();
        }

        private void LoadProductsData()
        {
           
            ProductRepository productRepository = new ProductRepository();
            var products = productRepository.GetBasicProductInfo();
            dgv2AdminProductTable.DataSource = products;

            /*CategoriesRepository categoriesRepository = new CategoriesRepository();
            var categories = categoriesRepository.GetAllCategories();
            guna2DataGridView1.DataSource = categories;*/

        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

            string searchQuery = txtSearch.Text;
            ProductRepository repo = new ProductRepository();
            DataTable searchResults = repo.SearchProductsByName(searchQuery);

            dgv2AdminProductTable.DataSource = searchResults;

            // Update the label to display the number of matches or reset to zero if no matches or search query is empty
            lblSearchCount.Text = string.IsNullOrWhiteSpace(searchQuery) || searchResults.Rows.Count == 0
                                  ? "0"
                                  : searchResults.Rows.Count.ToString();

        }

        private void dgv2AdminProductTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) return; // Prevent action on header click

            if (e.ColumnIndex == dgv2AdminProductTable.Columns["EditColumn"].Index)
            {
                int productId = Convert.ToInt32(dgv2AdminProductTable.Rows[e.RowIndex].Cells["dgv2ProductID"].Value);
                OpenEditForm(productId);
            }
            else if (e.ColumnIndex == dgv2AdminProductTable.Columns["DeleteColumn"].Index)
            {
                int productId = Convert.ToInt32(dgv2AdminProductTable.Rows[e.RowIndex].Cells["dgv2ProductID"].Value);
                ConfirmAndDeleteProduct(productId);
            }
        }

        private void OpenEditForm(int productId)
        {
            EditProductForm editForm = new EditProductForm(productId);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                RefreshDataGridView(); // Refresh data grid view to reflect changes
            }
        }

        private void ConfirmAndDeleteProduct(int productId)
        {
            if (MessageBox.Show("Are you sure you want to delete this product?", "Confirmation", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                // Assuming ProductRepository has a method DeleteProduct
                ProductRepository repo = new ProductRepository();
                if (repo.DeleteProduct(productId))
                {
                    MessageBox.Show("Product deleted successfully.");
                    RefreshDataGridView(); // Refresh data grid view to reflect changes
                }
                else
                {
                    MessageBox.Show("Error in deleting product.");
                }
            }
        }

        private void RefreshDataGridView()
        {
            ProductRepository repo = new ProductRepository();
            dgv2AdminProductTable.DataSource = repo.GetBasicProductInfo(); // Adjust method to your needs
        }

        private void dgv2AdminProductTable_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgv2AdminProductTable.ClearSelection(); // Clear selection after data binding
        }

        private void btndeleteProduct_Click(object sender, EventArgs e)
        {
            if (dgv2AdminProductTable.SelectedRows.Count > 0)
            {
                int rowIndex = dgv2AdminProductTable.SelectedRows[0].Index;
                if (rowIndex >= 0) // Make sure the selected row index is valid
                {
                    int productId = Convert.ToInt32(dgv2AdminProductTable.Rows[rowIndex].Cells["dgv2ProductID"].Value);
                    ConfirmAndDeleteProduct(productId);
                }
            }
            else
            {
                MessageBox.Show("Please select a product to delete.");
            }
        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            AddProductForm addForm = new AddProductForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                RefreshDataGridView(); // Refresh the DataGridView to show the new product
            }
        }
    }
}
