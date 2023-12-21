using RetailPOSSystem.UI.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RetailPOSSystem.UI.Forms
{   
    public partial class AdminDashboard : Form
    {
        private StoreInfoRepository storeInfoRepository;
        public AdminDashboard()
        {
            InitializeComponent();
            storeInfoRepository = new StoreInfoRepository();
            LoadStoreInfo();
            
        }

        private void LoadStoreInfo()
        {
            var storeInfo = storeInfoRepository.GetStoreInfo();
            if (storeInfo != null)
            {
                lblStoreName.Text = storeInfo.StoreName; // Assuming you have a Label named lblStoreName
            }
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {

        }




        //unnecessary event handlers

        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {

        }

        private void guna2ControlBoxMin_Click(object sender, EventArgs e)
        {

        }

        private void guna2CirclePictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void guna2CirclePictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void guna2GradientTopPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
