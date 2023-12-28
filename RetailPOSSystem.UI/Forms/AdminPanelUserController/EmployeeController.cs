using RetailPOSSystem.UI.Forms.AdminPanelUserController.MappingForm;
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
    public partial class EmployeeController : UserControl
    {
        private EmployeeRepository employeeRepository;

        public EmployeeController()
        {
            InitializeComponent();
            AdjustCellSpacing();
            employeeRepository = new EmployeeRepository();
        }

        private void AdjustCellSpacing()
        {
            int rowHeight = 30; 
            int verticalPadding = 10; 

            dgv5AdminEmployeeTable.RowTemplate.Height = rowHeight + verticalPadding;
            dgv5AdminEmployeeTable.BackgroundColor = this.BackColor; 

           
            foreach (DataGridViewColumn col in dgv5AdminEmployeeTable.Columns)
            {
                col.DefaultCellStyle.Padding = new Padding(0, verticalPadding / 2, 0, verticalPadding / 2);
            }
        }

        private void EmployeeController_Load(object sender, EventArgs e)
        {
            LoadEmployeeData();
        }

        private void LoadEmployeeData()
        {

            EmployeeRepository employeeRepository = new EmployeeRepository();
            var employees = employeeRepository.GetAllEmployees();
            dgv5AdminEmployeeTable.DataSource = employees;
            

        }

        private void dgv5AdminEmployeeTable_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgv5AdminEmployeeTable.ClearSelection();
        }

        private void dgv5AdminEmployeeTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) return;

            int employeeId = Convert.ToInt32(dgv5AdminEmployeeTable.Rows[e.RowIndex].Cells["dgv5EmployeeID"].Value);

            if (e.ColumnIndex == dgv5AdminEmployeeTable.Columns["EditColumn"].Index)
            {
                OpenEditEmployeeForm(employeeId);
            }
            else if (e.ColumnIndex == dgv5AdminEmployeeTable.Columns["DeleteColumn"].Index)
            {
                ConfirmAndDeleteEmployee(employeeId);
            }

        }

       

        private void OpenEditEmployeeForm(int employeeId)
        {
            EditEmployeeForm editForm = new EditEmployeeForm(employeeId);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadEmployeeData();
            }
        }
        private void ConfirmAndDeleteEmployee(int employeeId)
        {
            if (MessageBox.Show("Are you sure you want to delete this employee?", "Confirmation", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (employeeRepository.DeleteEmployee(employeeId))
                {
                    MessageBox.Show("Employee deleted successfully.");
                    LoadEmployeeData();
                }
                else
                {
                    MessageBox.Show("Error in deleting employee.");
                }
            }
        }

        private void btnAddEmployee_Click(object sender, EventArgs e)
        {
            AddEmployeeForm addForm = new AddEmployeeForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadEmployeeData();
            }
        }

        private void btndeleteEmployee_Click(object sender, EventArgs e)
        {
            if (dgv5AdminEmployeeTable.SelectedRows.Count > 0)
            {
                int rowIndex = dgv5AdminEmployeeTable.SelectedRows[0].Index;
                if (rowIndex >= 0)
                {
                    int employeeId = Convert.ToInt32(dgv5AdminEmployeeTable.Rows[rowIndex].Cells["dgv5EmployeeID"].Value);
                    ConfirmAndDeleteEmployee(employeeId);
                }
            }
            else
            {
                MessageBox.Show("Please select an employee to delete.");
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadEmployeeData();
            txtSearch.Text = string.Empty; 
            lblSearchCount.Text = "0"; 
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchQuery = txtSearch.Text;
            List<EmployeeModel> searchResults = employeeRepository.SearchEmployees(searchQuery);

            dgv5AdminEmployeeTable.DataSource = searchResults;
            lblSearchCount.Text = searchResults.Count.ToString();
        }

        private void btnAssignCredentials_Click(object sender, EventArgs e)
        {
            if (dgv5AdminEmployeeTable.SelectedRows.Count > 0)
            {
                int employeeId = Convert.ToInt32(dgv5AdminEmployeeTable.SelectedRows[0].Cells["dgv5EmployeeID"].Value);
                AssignCredentialsForm assignForm = new AssignCredentialsForm(employeeId);
                assignForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Please select an employee to assign credentials.");
            }

        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
