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

namespace RetailPOSSystem.UI.Forms.AdminPanelUserController.MappingForm
{
    public partial class AssignCredentialsForm : Form
    {
        private readonly int _employeeId;
        

        public AssignCredentialsForm(int employeeId)
        {
            InitializeComponent();
            _employeeId = employeeId;
            LoadUserList();
        }

        private void AssignCredentialsForm_Load(object sender, EventArgs e)
        {
            LoadMappingData();
        }
        private void LoadUserList()
        {
            UserRepository userRepo = new UserRepository();
            UserEmployeeMapRepository mapRepo = new UserEmployeeMapRepository();
            var users = userRepo.GetAllUsers();
            var filteredUsers = users.Where(user => !mapRepo.IsUserAlreadyMapped(user.UserID)).ToList();

            cmbUserList.DataSource = filteredUsers;
            cmbUserList.DisplayMember = "Username";
            cmbUserList.ValueMember = "UserID";
        }

        private void LoadMappingData()
        {
            UserEmployeeMapRepository mapRepo = new UserEmployeeMapRepository();
            var mappingTable = mapRepo.GetAllMappingsWithDetails();
            dgvMapping.DataSource = mappingTable;
        }

        private void btnAssign_Click(object sender, EventArgs e)
        {
            int selectedUserId = (int)cmbUserList.SelectedValue;

            UserEmployeeMapModel newMapping = new UserEmployeeMapModel
            {
                UserID = selectedUserId,
                EmployeeID = _employeeId 
            };

            UserEmployeeMapRepository mapRepo = new UserEmployeeMapRepository();
            if (mapRepo.AddMapping(newMapping))
            {
                MessageBox.Show("Credentials assigned successfully.");
                LoadMappingData(); 
            }
            else
            {
                MessageBox.Show("Failed to assign credentials.");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvMapping.SelectedRows.Count > 0)
            {
                int selectedRowIndex = dgvMapping.SelectedRows[0].Index;
                int employeeId = Convert.ToInt32(dgvMapping.Rows[selectedRowIndex].Cells["EmployeeID"].Value);
                int userId = Convert.ToInt32(dgvMapping.Rows[selectedRowIndex].Cells["UserID"].Value);

                
                DialogResult dialogResult = MessageBox.Show("Are you sure you want to delete this mapping?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dialogResult == DialogResult.Yes)
                {
                    UserEmployeeMapRepository mapRepo = new UserEmployeeMapRepository();
                    if (mapRepo.DeleteMapping(userId, employeeId))
                    {
                        MessageBox.Show("Mapping deleted successfully.");
                        LoadMappingData();
                    }
                    else
                    {
                        MessageBox.Show("Error deleting mapping.");
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a mapping to delete.");
            }
        }

        private void dgvMapping_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvMapping.ClearSelection();
        }

        private void dgvMapping_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
