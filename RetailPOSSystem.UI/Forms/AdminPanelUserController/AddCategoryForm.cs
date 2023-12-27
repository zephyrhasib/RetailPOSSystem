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

namespace RetailPOSSystem.UI.Forms.AdminPanelUserController
{
    public partial class AddCategoryForm : Form
    {
        public AddCategoryForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string categoryName = txtCategoryName.Text; 
            string description = txtDescription.Text; 

            
            if (!ValidationHelper.IsValidString(categoryName))
            {
                MessageBox.Show("Please enter a valid category name.");
                return;
            }

            if (!ValidationHelper.IsValidString(description))
            {
                MessageBox.Show("Please enter a valid description.");
                return;
            }

            CategoriesRepository repo = new CategoriesRepository();
            if (repo.AddCategory(categoryName, description))
            {
                MessageBox.Show("Category added successfully.");
                this.DialogResult = DialogResult.OK; 
                this.Close(); 
            }
            else
            {
                MessageBox.Show("Error adding category.");
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void AddCategoryForm_Load(object sender, EventArgs e)
        {

        }
    }
}
