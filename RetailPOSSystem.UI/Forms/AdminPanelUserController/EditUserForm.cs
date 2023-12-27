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
    public partial class EditUserForm : Form
    {
        private readonly int userId;
        private UserRepository repo;
        public EditUserForm(int userId)
        {
           
            InitializeComponent();
            this.userId = userId;
            repo = new UserRepository();

            LoadUserData();
        }
        private void LoadUserData()
        {
            UserModel user = repo.GetUserById(userId);
            if (user != null)
            {
                lblUserID.Text = user.UserID.ToString(); 
                txtUsername.Text = user.Username;
               
                cmbRole.SelectedItem = user.Role;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            
            if (!ValidationHelper.IsValidString(txtUsername.Text))
            {
                MessageBox.Show("Username cannot be empty.");
                return;
            }

            
            if (!ValidationHelper.IsValidString(txtPassword.Text))
            {
                MessageBox.Show("Password cannot be empty.");
                return;
            }

            
            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

           
            if (!ValidationHelper.IsValidString(cmbRole.SelectedItem?.ToString()))
            {
                MessageBox.Show("Please select a valid role.");
                return;
            }

           
            UserModel updatedUser = new UserModel
            {
                UserID = userId,
                Username = txtUsername.Text,
                Password = txtPassword.Text, 
                Role = cmbRole.SelectedItem.ToString()
            };

            if (repo.UpdateUser(updatedUser))
            {
                MessageBox.Show("User updated successfully.");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Error updating user.");
            }
        }

        private void EditUserForm_Load(object sender, EventArgs e)
        {

        }

        private void lblUserID_Click(object sender, EventArgs e)
        {

        }
    }
}
