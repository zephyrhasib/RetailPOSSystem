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

namespace RetailPOSSystem.UI.Forms.Controller
{
    public partial class CategoriesController : UserControl
    {
        public CategoriesController()
        {
            InitializeComponent();

        }

        private void CategoriesController_Load(object sender, EventArgs e)
        {
           LoadCategoriesData();
        }

        private void LoadCategoriesData()
        {
            CategoriesRepository categoriesRepository = new CategoriesRepository();
            var categories = categoriesRepository.GetAllCategories();
            guna2DataGridView1.DataSource = categories;
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
