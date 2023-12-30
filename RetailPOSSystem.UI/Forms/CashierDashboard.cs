using RetailPOSSystem.UI.Forms.CashierPanelUserController;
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

namespace RetailPOSSystem.UI.Forms
{
    public partial class CashierDashboard :MetroFramework.Forms.MetroForm
    {
        public string UserName { get; set; }
        public string UserRole { get; set; }
        
        public CashierDashboard()
        {
            InitializeComponent();
            
        }

        private void CashierDashboard_Load(object sender, EventArgs e)
        {
            
            
            
            lblUsername.Text = UserName;
            lblRole.Text = UserRole;

            LoadProductDetails();
            dgvProductSelection.ClearSelection();

        }


        public void LoadProductDetails()
        {
            string error;
            string query = "SELECT * FROM ProductDetailsView"; 
            DataTable productDetails = DataAccess.GetData(query, out error);

            if (productDetails != null)
            {
                dgvProductSelection.DataSource = productDetails; 
                dgvProductSelection.Refresh();
            }
            else
            {
                
                Console.WriteLine("Error fetching product details: " + error);
            }
        }




        private void CashierDashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void guna2Panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        

        private void btnOpenCustomerForm_Click(object sender, EventArgs e)
        {
            CustomerManagementForm customerManagementForm = new CustomerManagementForm();
            customerManagementForm.ShowDialog();

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
            
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void guna2ImageButton1_Click(object sender, EventArgs e)
        {

        }
    }
}
