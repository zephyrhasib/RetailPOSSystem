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
    public partial class UsersController : UserControl
    {
        UserRepository repo;
        public UsersController()
        {
            InitializeComponent();
            AdjustCellSpacing();
            repo = new UserRepository();
        }

        private void AdjustCellSpacing()
        {
            int rowHeight = 30; // Adjust this as per your design
            int verticalPadding = 10; // Spacing between cells

            dgv4AdminUserTable.RowTemplate.Height = rowHeight + verticalPadding;
            dgv4AdminUserTable.BackgroundColor = this.BackColor; // Set the DataGridView's background color to match the form's background

            // Set padding for each cell
            foreach (DataGridViewColumn col in dgv4AdminUserTable.Columns)
            {
                col.DefaultCellStyle.Padding = new Padding(0, verticalPadding / 2, 0, verticalPadding / 2);
            }
        }

        private void UsersController_Load(object sender, EventArgs e)
        {
            LoadUsersData();
        }

        private void LoadUsersData()
        {

            var users = repo.GetAllUsers();
            dgv4AdminUserTable.DataSource = new BindingList<UserModel>(users);
            dgv4AdminUserTable.ClearSelection();

        }

        private void dgv4AdminUserTable_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgv4AdminUserTable.ClearSelection();
        }

        

        private void dgv4AdminUserTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) return; // Ignore header clicks

            int userId = Convert.ToInt32(dgv4AdminUserTable.Rows[e.RowIndex].Cells["dgv4UserID"].Value);

            if (e.ColumnIndex == dgv4AdminUserTable.Columns["EditColumn"].Index)
            {
                OpenEditUserForm(userId);
            }
            else if (e.ColumnIndex == dgv4AdminUserTable.Columns["DeleteColumn"].Index)
            {
                ConfirmAndDeleteUser(userId);
            }
        }

        private void OpenEditUserForm(int userId)
        {
            EditUserForm editForm = new EditUserForm(userId);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadUsersData();
            }
        }
        private void ConfirmAndDeleteUser(int userId)
        {
            if (MessageBox.Show("Are you sure you want to delete this user?", "Confirmation", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (repo.DeleteUser(userId))
                {
                    MessageBox.Show("User deleted successfully.");
                    LoadUsersData();
                }
                else
                {
                    MessageBox.Show("Error in deleting user.");
                }
            }
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            AddUserForm addUserForm = new AddUserForm();
            if (addUserForm.ShowDialog() == DialogResult.OK)
            {
                LoadUsersData();
            }
        }

        private void btndeleteUser_Click(object sender, EventArgs e)
        {
            if (dgv4AdminUserTable.SelectedRows.Count > 0)
            {
                int rowIndex = dgv4AdminUserTable.SelectedRows[0].Index;
                if (rowIndex >= 0) // Ensure the selected row index is valid
                {
                    int userId = Convert.ToInt32(dgv4AdminUserTable.Rows[rowIndex].Cells["dgv4UserID"].Value);
                    ConfirmAndDeleteUser(userId);
                }
            }
            else
            {
                MessageBox.Show("Please select a user to delete.");
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadUsersData();
            lblSearchCount.Text = "0";
            txtSearch.Text = string.Empty;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchQuery = txtSearch.Text;
            List<UserModel> searchResults;

            if (string.IsNullOrWhiteSpace(searchQuery))
            {
                searchResults = repo.GetAllUsers();
                lblSearchCount.Text = "0";
            }
            else
            {
                searchResults = repo.SearchUsers(searchQuery);
                lblSearchCount.Text = searchResults.Count.ToString();
            }

            dgv4AdminUserTable.DataSource = new BindingList<UserModel>(searchResults);

        }
    }
}
