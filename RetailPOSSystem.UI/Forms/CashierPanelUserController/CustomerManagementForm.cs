using RetailPOSSystem.UI.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RetailPOSSystem.UI.Forms.CashierPanelUserController
{
    public partial class CustomerManagementForm : Form
    {
        public CustomerManagementForm()
        {
            InitializeComponent();
            btnUpdate.Enabled = false;
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void LoadCustomersData()
        {
            string query = "SELECT CustomerID, CustomerName, PhoneNumber, CustomerEmail, CustomerAddress FROM Customers";
            string error;
            DataTable customersData = DataAccess.GetData(query, out error);

            if (customersData != null)
            {
                dgvCustomerTable.AutoGenerateColumns = false;
                dgvCustomerTable.DataSource = customersData;
                dgvCustomerTable.Refresh();
            }
            else
            {
                
                MessageBox.Show("Error loading data: " + error);
            }
        }


        private void btnLoadCustomer_Click(object sender, EventArgs e)
        {
            LoadCustomersData();
            dgvCustomerTable.ClearSelection();

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {

            LoadCustomersData();
            dgvCustomerTable.ClearSelection();
            ClearInputFields();
            btnUpdate.Enabled = false;
            btnAdd.Enabled = true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            string customerName = txtCustomerName.Text.Trim();
            string phoneNumber = txtPhoneNumber.Text.Trim();
            string customerEmail = txtCustomerEmail.Text.Trim();
            string customerAddress = txtCustomerAddress.Text.Trim();

            if (!ValidationHelper.IsValidString(customerName))
            {
                MessageBox.Show("Please enter a valid customer name.");
                return;
            }

            if (!ValidationHelper.IsValidString(phoneNumber))
            {
                MessageBox.Show("Please enter a valid phone number.");
                return;
            }

            
            if (CustomerExists(customerEmail))
            {
                MessageBox.Show("A customer with the same email already exists.");
                return;
            }

            string query = $"INSERT INTO Customers (CustomerName, PhoneNumber, CustomerEmail, CustomerAddress) " +
                           $"VALUES ('{customerName}', '{phoneNumber}', '{customerEmail}', '{customerAddress}')";

            string error;
            DataAccess.ExecuteData(query, out error);

            if (string.IsNullOrEmpty(error))
            {
                MessageBox.Show("Customer added successfully.");
                ClearInputFields();
                LoadCustomersData();
            }
            else
            {
                MessageBox.Show("Error adding customer: " + error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvCustomerTable.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgvCustomerTable.SelectedRows[0];
                txtCustomerName.Text = selectedRow.Cells["dgvName"].Value.ToString();
                txtPhoneNumber.Text = selectedRow.Cells["dgvPhone"].Value.ToString();
                txtCustomerEmail.Text = selectedRow.Cells["dgvEmail"].Value.ToString();
                txtCustomerAddress.Text = selectedRow.Cells["dgvAddress"].Value.ToString();

                btnUpdate.Enabled = true; 
                btnAdd.Enabled = false;
            }
            else
            {
                MessageBox.Show("Please select a customer to edit.");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvCustomerTable.SelectedRows.Count > 0)
            {
                int customerId = Convert.ToInt32(dgvCustomerTable.SelectedRows[0].Cells["dgvID"].Value);
                string customerName = txtCustomerName.Text.Trim();
                string phoneNumber = txtPhoneNumber.Text.Trim();
                string customerEmail = txtCustomerEmail.Text.Trim(); 
                string customerAddress = txtCustomerAddress.Text.Trim(); 

               
                if (!ValidationHelper.IsValidString(customerName))
                {
                    MessageBox.Show("Please enter a valid customer name.");
                    return;
                }

                if (!ValidationHelper.IsValidString(phoneNumber))
                {
                    MessageBox.Show("Please enter a valid phone number.");
                    return;
                }

                
                string query = $"UPDATE Customers SET CustomerName = '{customerName}', PhoneNumber = '{phoneNumber}', " +
                               $"CustomerEmail = '{customerEmail}', CustomerAddress = '{customerAddress}' WHERE CustomerID = {customerId}";

                string error;
                DataAccess.ExecuteData(query, out error);

                if (string.IsNullOrEmpty(error))
                {
                    MessageBox.Show("Customer updated successfully.");
                    LoadCustomersData(); 
                    ClearInputFields(); 
                    btnUpdate.Enabled = false; 
                    btnAdd.Enabled = true;
                }
                else
                {
                    MessageBox.Show("Error updating customer: " + error);
                }
            }
            else
            {
                MessageBox.Show("Please select a customer to update.");
            }
        }

        private void ClearInputFields()
        {
            
            txtCustomerName.Text = string.Empty;
            txtPhoneNumber.Text = string.Empty;
            txtCustomerEmail.Text = string.Empty;
            txtCustomerAddress.Text = string.Empty;
        }

        private void CustomerManagementForm_Load(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCustomerTable.SelectedRows.Count > 0)
            {
                int customerId = Convert.ToInt32(dgvCustomerTable.SelectedRows[0].Cells["dgvID"].Value);
                string message = "Are you sure you want to delete the selected customer?";
                var result = MessageBox.Show(message, "Delete Customer", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    string query = $"DELETE FROM Customers WHERE CustomerID = {customerId}";
                    string error;
                    DataAccess.ExecuteData(query, out error);

                    if (string.IsNullOrEmpty(error))
                    {
                        MessageBox.Show("Customer deleted successfully.");
                        LoadCustomersData();
                    }
                    else
                    {
                        MessageBox.Show("Error deleting customer: " + error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a customer to delete.");
            }
        }

        private void dgvCustomerTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) 
            {
                DataGridViewRow row = dgvCustomerTable.Rows[e.RowIndex];

                lblCustomerID.Text = "Customer ID: " + row.Cells["dgvID"].Value?.ToString();

                txtCustomerName.Text = row.Cells["dgvName"].Value?.ToString() ?? "";
                txtPhoneNumber.Text = row.Cells["dgvPhone"].Value?.ToString() ?? "";
                txtCustomerEmail.Text = row.Cells["dgvEmail"].Value?.ToString() ?? "";
                txtCustomerAddress.Text = row.Cells["dgvAddress"].Value?.ToString() ?? "";
            }
        }


        private bool CustomerExists(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false; 
            }

            string query = $"SELECT COUNT(*) FROM Customers WHERE CustomerEmail = '{email}'";
            string error;
            DataTable result = DataAccess.GetData(query, out error);

            if (!string.IsNullOrEmpty(error))
            {
                MessageBox.Show("Error checking customer existence: " + error);
                return false;
            }

            return result.Rows.Count > 0 && Convert.ToInt32(result.Rows[0][0]) > 0;
        }
    }
}
