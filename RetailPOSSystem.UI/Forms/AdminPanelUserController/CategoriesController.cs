using RetailPOSSystem.UI.Forms.AdminPanelUserController;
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

namespace RetailPOSSystem.UI.Forms.Controller
{
    public partial class CategoriesController : UserControl
    {
        public CategoriesController()
        {
            InitializeComponent();
            AdjustCellSpacing();
        }

        private void CategoriesController_Load(object sender, EventArgs e)
        {
           LoadCategoriesData();
        }

        private void LoadCategoriesData()
        {
            CategoriesRepository categoriesRepository = new CategoriesRepository();
            var categories = categoriesRepository.GetAllCategories();
            guna2DataGridView1.DataSource = categories;
            
        }

        private void AdjustCellSpacing()
        {
            int rowHeight = 30; 
            int verticalPadding = 10; 

            guna2DataGridView1.RowTemplate.Height = rowHeight + verticalPadding;
            guna2DataGridView1.BackgroundColor = this.BackColor;

            
            foreach (DataGridViewColumn col in guna2DataGridView1.Columns)
            {
                col.DefaultCellStyle.Padding = new Padding(0, verticalPadding / 2, 0, verticalPadding / 2);
            }
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1)
            {
                return; 
            }
            if (e.ColumnIndex == guna2DataGridView1.Columns["DeleteColumn"].Index)
            {
                ConfirmAndDeleteCategory(e.RowIndex);
            }
            else if (e.ColumnIndex == guna2DataGridView1.Columns["EditColumn"].Index)
            {
                OpenEditForm(e.RowIndex);
            }
        }
        private void ConfirmAndDeleteCategory(int rowIndex)
        {
            int categoryId = Convert.ToInt32(guna2DataGridView1.Rows[rowIndex].Cells["dgv1CategoryID"].Value);
            DialogResult result = MessageBox.Show("Are you sure you want to delete this category?", "Confirmation", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                var repo = new CategoriesRepository();
                if (repo.DeleteCategory(categoryId))
                {
                    MessageBox.Show("Category deleted successfully.");
                    RefreshDataGridView();
                }
                else
                {
                    MessageBox.Show("Error in deleting category.");
                }
            }
        }
        private void OpenEditForm(int rowIndex)
        {
            int categoryId = Convert.ToInt32(guna2DataGridView1.Rows[rowIndex].Cells["dgv1CategoryID"].Value);
            string categoryName = guna2DataGridView1.Rows[rowIndex].Cells["dgv1categoryName"].Value.ToString();
            string description = guna2DataGridView1.Rows[rowIndex].Cells["dgv1Description"].Value.ToString();

            
            EditCategoriesController editController = new EditCategoriesController(categoryId, categoryName, description);

            
            Form containerForm = new Form
            {
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Width = editController.Width + 16, 
                Height = editController.Height + 39, 
                MaximizeBox = false,
                MinimizeBox = false
            };

            
            containerForm.Controls.Add(editController);
            editController.Dock = DockStyle.Fill;

            
            var dialogResult = containerForm.ShowDialog();

            
            if (dialogResult == DialogResult.OK || editController.IsSuccessful)
            {
                RefreshDataGridView();
            }
        }
        public event EventHandler<int> EditCategory;

        
        private void OnEditButtonClicked(int categoryId)
        {
            EditCategory?.Invoke(this, categoryId);
        }
        public void RefreshData()
        {
            CategoriesRepository repo = new CategoriesRepository();
            DataTable dt = repo.GetAllCategories();
            guna2DataGridView1.DataSource = null; 
            guna2DataGridView1.DataSource = dt;   
        }

        private void RefreshDataGridView()
        {
            var repo = new CategoriesRepository();
            guna2DataGridView1.DataSource = repo.GetAllCategories();
        }

        private void guna2DataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            guna2DataGridView1.ClearSelection();
        }

        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            AddCategoryForm addForm = new AddCategoryForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                
                RefreshDataGridView();
            }



        }

        private void btndeleteCategory_Click(object sender, EventArgs e)
        {
            if (guna2DataGridView1.SelectedRows.Count > 0)
            {
                int rowIndex = guna2DataGridView1.SelectedRows[0].Index;
                ConfirmAndDeleteCategory(rowIndex);
            }
            else
            {
                MessageBox.Show("Please select a category to delete.");
            }
        }
        private void ShowEditCategoryForm(EditCategoriesController controller)
        {
            Form containerForm = new Form
            {
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Width = controller.Width + 16,
                Height = controller.Height + 39,
                MaximizeBox = false,
                MinimizeBox = false
            };

            containerForm.Controls.Add(controller);
            controller.Dock = DockStyle.Fill;

            var dialogResult = containerForm.ShowDialog();

            if (dialogResult == DialogResult.OK || controller.IsSuccessful)
            {
                RefreshDataGridView();

            }

        }


        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchQuery = txtSearch.Text;
            CategoriesRepository repo = new CategoriesRepository();
            DataTable searchResults = repo.SearchCategoriesByName(searchQuery);

            guna2DataGridView1.DataSource = searchResults;

            
            if (string.IsNullOrWhiteSpace(searchQuery) || searchResults.Rows.Count == 0)
            {
                lblSearchCount.Text = "0"; 
            }
            else
            {
                lblSearchCount.Text = searchResults.Rows.Count.ToString(); 
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadCategoriesData();
            lblSearchCount.Text = "0";
            txtSearch.Text = "";
        }
    }
}
