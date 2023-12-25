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
            string categoryName = txtCategoryName.Text; // Get the category name from the text box
            string description = txtDescription.Text; // Get the description from the text box

            // Validate the inputs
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
                this.DialogResult = DialogResult.OK; // Set the dialog result
                this.Close(); // Close the form
            }
            else
            {
                MessageBox.Show("Error adding category.");
            }
        }
    }
}
