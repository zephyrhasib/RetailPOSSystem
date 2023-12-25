using RetailPOSSystem.UI.Helpers;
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
    public partial class EditCategoriesController : UserControl
    {
        private int _categoryId;
        public bool IsSuccessful { get; private set; }

        public EditCategoriesController(int dgv1CategoryId, string dgv1categoryName, string dgv1Description)
        {
            InitializeComponent();
            _categoryId = dgv1CategoryId;
            txtCategoryName.Text = dgv1categoryName;
            txtDescription.Text = dgv1Description;
        }
        
        public EditCategoriesController(int dgv1CategoryId)
        {
           InitializeComponent();
            _categoryId = dgv1CategoryId;
          
        }
        public EditCategoriesController()
        {
            InitializeComponent();
            _categoryId = -1; // Indicate that this is a new category
        }

        private void EditCategoryFormController_Load(object sender, EventArgs e)
        {

        }
        public event EventHandler SaveCompleted;

        // Call this method when the save operation is successful
        private void OnSaveCompleted()
        {
            SaveCompleted?.Invoke(this, EventArgs.Empty);
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidationHelper.IsValidString(txtCategoryName.Text))
            {
                MessageBox.Show("Please enter a valid category name.");
                return;
            }

            var repo = new CategoriesRepository();
            if (repo.UpdateCategory(_categoryId, txtCategoryName.Text, txtDescription.Text))
            {
                MessageBox.Show("Category updated successfully.");
                IsSuccessful = true;
                this.ParentForm.Close();
            }
            else
            {
                MessageBox.Show("Error in updating category.");
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
