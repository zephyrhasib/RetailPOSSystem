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
            int rowHeight = 30; 
            int verticalPadding = 10; 

            dgv2AdminProductTable.RowTemplate.Height = rowHeight + verticalPadding;
            dgv2AdminProductTable.BackgroundColor = this.BackColor; 
            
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

            

        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

            string searchQuery = txtSearch.Text;
            ProductRepository repo = new ProductRepository();
            DataTable searchResults = repo.SearchProductsByName(searchQuery);

            dgv2AdminProductTable.DataSource = searchResults;

            
            lblSearchCount.Text = string.IsNullOrWhiteSpace(searchQuery) || searchResults.Rows.Count == 0
                                  ? "0"
                                  : searchResults.Rows.Count.ToString();

        }

        private void dgv2AdminProductTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) return; 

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
                RefreshDataGridView(); 
            }
        }

        private void ConfirmAndDeleteProduct(int productId)
        {
            if (MessageBox.Show("Are you sure you want to delete this product?", "Confirmation", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                
                ProductRepository repo = new ProductRepository();
                if (repo.DeleteProduct(productId))
                {
                    MessageBox.Show("Product deleted successfully.");
                    RefreshDataGridView(); 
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
            dgv2AdminProductTable.DataSource = repo.GetBasicProductInfo(); 
        }

        private void dgv2AdminProductTable_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgv2AdminProductTable.ClearSelection(); 
        }

        private void btndeleteProduct_Click(object sender, EventArgs e)
        {
            if (dgv2AdminProductTable.SelectedRows.Count > 0)
            {
                int rowIndex = dgv2AdminProductTable.SelectedRows[0].Index;
                if (rowIndex >= 0) 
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
                RefreshDataGridView(); 
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadProductsData();
            lblSearchCount.Text = "0";
            txtSearch.Text = "";
        }

        private void btnBarcodeAssigner_Click(object sender, EventArgs e)
        {

        }

        private void btnCategoryAssigner_Click(object sender, EventArgs e)
        {

        }
    }
}
