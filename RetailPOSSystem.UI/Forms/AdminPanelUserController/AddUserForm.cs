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
    public partial class AddUserForm : Form
    {
        private UserRepository repo;

        public AddUserForm()
        {
            InitializeComponent();
            repo = new UserRepository();
        }

        private void AddUserForm_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validate username
            if (!ValidationHelper.IsValidString(txtUsername.Text))
            {
                MessageBox.Show("Username cannot be empty.");
                return;
            }

            // Validate password
            if (!ValidationHelper.IsValidString(txtPassword.Text))
            {
                MessageBox.Show("Password cannot be empty.");
                return;
            }

            // Validate password confirmation
            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

            // Validate role
            if (!ValidationHelper.IsValidString(cmbRole.SelectedItem?.ToString()))
            {
                MessageBox.Show("Please select a role.");
                return;
            }

            // Create a new UserModel instance with the input data
            UserModel newUser = new UserModel
            {
                Username = txtUsername.Text,
                Password = txtPassword.Text, // Consider hashing the password
                Role = cmbRole.SelectedItem.ToString()
            };

            // Save the new user
            if (repo.CreateUser(newUser))
            {
                MessageBox.Show("User created successfully.");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Error creating user.");
            }
        }
    }
    
}
