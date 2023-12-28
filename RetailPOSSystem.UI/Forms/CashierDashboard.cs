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
        private ProductRepository _productRepository;
        public CashierDashboard()
        {
            InitializeComponent();
            _productRepository = new ProductRepository();
        }

        private void CashierDashboard_Load(object sender, EventArgs e)
        {
            
            
            
            lblUsername.Text = UserName;
            lblRole.Text = UserRole;
            LoadProducts();
        }

        private void LoadProducts()
        {
            var products = _productRepository.GetAllProducts();
            dgvProductView.DataSource = products; 
        }

        private void CashierDashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void dgvProductView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
