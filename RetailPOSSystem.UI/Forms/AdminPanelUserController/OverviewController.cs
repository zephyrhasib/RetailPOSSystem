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
    public partial class OverviewController : UserControl
    {
        public OverviewController()
        {
            InitializeComponent();
        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void OverviewController_Load(object sender, EventArgs e)
        {
            LoadTotalProductsCount();
            LoadTotalCategoriesCount();
            LoadTotalBrandsCount();
        }

        private void LoadTotalProductsCount()
        {
            ProductRepository productRepo = new ProductRepository();
            int totalProducts = productRepo.GetTotalProductCount();
            lblTotalProduct.Text = totalProducts.ToString(); 
        }

        private void LoadTotalCategoriesCount()
        {
            CategoriesRepository categoriesRepo = new CategoriesRepository();
            int totalCategories = categoriesRepo.GetTotalCategoryCount();
            lblTotalCategories.Text = totalCategories.ToString();
        }

        private void LoadTotalBrandsCount()
        {
            BrandRepo brandRepo = new BrandRepo();
            int totalBrands = brandRepo.GetTotalBrandCount();
            lblTotalBrand.Text = totalBrands.ToString();
        }

    }
}
