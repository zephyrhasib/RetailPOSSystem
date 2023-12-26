using RetailPOSSystem.UI.Forms.Controller;
using RetailPOSSystem.UI.Repositories;
using RetailPOSSystem.UI.Forms.AdminPanelUserController;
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
        private CategoriesController categoriesController;
        private EditCategoriesController editCategoriesController;

        public string UserName { get; set; }
        public string UserRole { get; set; }

        

        public AdminDashboard()
        {
            storeInfoRepository = new StoreInfoRepository();
            InitializeComponent();
            LoadStoreInfo();
            this.FormClosed += new FormClosedEventHandler(DashboardForm_FormClosed);

            categoriesController = new CategoriesController();
            categoriesController.EditCategory += CategoriesController_EditCategory;
            categoriesController.Dock = DockStyle.Fill;
            this.Controls.Add(categoriesController);

            var controlImageMap = new Dictionary<Control, string>
            {
                { btnMenuLogOut, "Exit.png" },
                { btnMenuOverview, "dashboard.png" },
                { btnMenuCategories, "Categories.png" },
                { btnMenuProducts, "Product.png" },
                { btnMenuSales, "SalesHistory.png" },
                {btnMenuUsers, "Users.png" },
                {adminPictureBox,"Stewi.jpg" }
                
                 // Add more controls and their corresponding images
            };


            LoadImagesIntoControls(controlImageMap);
        }



      
        private void LoadImageIntoPictureBox(string imageName)
        {
            string imagePath = Path.Combine(Application.StartupPath, "Resources", imageName);

            try
            {
                getMenuImage.Image = Image.FromFile(imagePath);
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show($"Image file not found: {imagePath}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Optionally set a default image or clear the existing image
                getMenuImage.Image = null;
            }
            catch (Exception ex) // To catch other possible exceptions
            {
                MessageBox.Show($"Error loading image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Handle other exceptions as needed
            }
        }


        private void LoadImagesIntoControls(Dictionary<Control, string> controlImageMap)
        {
            foreach (var pair in controlImageMap)
            {
                Control control = pair.Key;
                string imageName = pair.Value;
                string imagePath = Path.Combine(Application.StartupPath, "Resources", imageName);

                try
                {
                    switch (control)
                    {
                        case Guna.UI2.WinForms.Guna2Button guna2Button:
                            guna2Button.Image = Image.FromFile(imagePath);
                            break;
                        case Button winFormsButton:
                            winFormsButton.Image = Image.FromFile(imagePath);
                            break;
                        case PictureBox pictureBox:
                            pictureBox.Image = Image.FromFile(imagePath);
                            break;
                            // Add more cases for other control types if needed
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading image for control: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    // Handle the exception as needed
                }
            }
        }


        private void LoadStoreInfo()
        {
            var storeInfo = storeInfoRepository.GetStoreName();
            if (storeInfo != null)
            {
                tilebtnStoreName.Text = storeInfo.StoreName; // Assuming you have a Label named lblStoreName
            }
        }

        private void guna2TileButton1_Click(object sender, EventArgs e)
        {

        }

        private void metroLabel1_Click(object sender, EventArgs e)
        {

        }

        private void guna2TileButtonRule_Click(object sender, EventArgs e)
        {

        }

        private void DashboardForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }


        private void AdminDashboard_Load(object sender, EventArgs e)
        {
            btnMenuOverview_Click(btnMenuOverview, EventArgs.Empty);
            btnUserName.Text = UserName;
            lblUserRole.Text = UserRole;
        }

        //



        private void CategoriesController_EditCategory(object sender, int categoryId)
        {
            // Assuming EditCategoriesController takes a categoryId as a parameter
            editCategoriesController = new EditCategoriesController(categoryId);
            editCategoriesController.SaveCompleted += EditCategoriesController_SaveCompleted;
            editCategoriesController.Dock = DockStyle.Fill;
            this.Controls.Add(editCategoriesController);
            categoriesController.Hide();
        }

        private void EditCategoriesController_SaveCompleted(object sender, EventArgs e)
        {
            this.Controls.Remove(editCategoriesController);
            editCategoriesController.Dispose();
            editCategoriesController = null;
            categoriesController.Show();
            categoriesController.RefreshData(); // Make sure to implement RefreshData method in categoriesController
        }



        //Menu Click Events

        private void btnMenuCategories_Click(object sender, EventArgs e)
        {
            LoadImageIntoPictureBox("Categories.png");
            getbtnMenuName.Text = "Manage Categories";
            gunaCusGraPanel2LayerRow2.Controls.Clear();

            CategoriesController ctg1 = new CategoriesController();
            ctg1.Dock = DockStyle.Fill;
            gunaCusGraPanel2LayerRow2.Controls.Add(ctg1);
        }

        private void btnMenuProducts_Click(object sender, EventArgs e)
        {
            LoadImageIntoPictureBox("Product.png");
            getbtnMenuName.Text = "Manage Products";
            gunaCusGraPanel2LayerRow2.Controls.Clear();

            ProductController prd1 = new ProductController();
            prd1.Dock = DockStyle.Fill;
            gunaCusGraPanel2LayerRow2.Controls.Add(prd1);
        }

        private void btnMenuSales_Click(object sender, EventArgs e)
        {
            LoadImageIntoPictureBox("SalesHistory.png");
            getbtnMenuName.Text = "Manage Sales History";
            gunaCusGraPanel2LayerRow2.Controls.Clear();
        }

        private void btnMenuStoreInfo_Click(object sender, EventArgs e)
        {
            
            LoadImageIntoPictureBox("Shop@2x.png");
            getbtnMenuName.Text = "Manage Store Info";
            gunaCusGraPanel2LayerRow2.Controls.Clear();

            StoreInfoController str1 = new StoreInfoController();
            str1.Dock = DockStyle.Fill;
            gunaCusGraPanel2LayerRow2.Controls.Add(str1);
        }

       

        private void btnMenuLogOut_Click(object sender, EventArgs e)
        {
            // Displaying a confirmation dialog box
            DialogResult dialogResult = MessageBox.Show("Are you sure you want to log out?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            // Checking the dialog result
            if (dialogResult == DialogResult.Yes)
            {
                Application.Exit(); // Exit the application if the user clicks 'Yes'
            }
            // If the user clicks 'No', the application will not exit and the event handler ends
        }

        private void btnMenuOverview_Click(object sender, EventArgs e)
        {
            getbtnMenuName.Text = "Overview";
            LoadImageIntoPictureBox("dashboard.png");
            gunaCusGraPanel2LayerRow2.Controls.Clear();
            OverviewController overview = new OverviewController();
            overview.Dock = DockStyle.Fill;
            gunaCusGraPanel2LayerRow2.Controls.Add(overview);
        }

        private void btnMenuEmployees_Click(object sender, EventArgs e)
        {
            LoadImageIntoPictureBox("Employee.png");
            getbtnMenuName.Text = "Manage Employee";
            gunaCusGraPanel2LayerRow2.Controls.Clear();

            EmployeeController emp1 = new EmployeeController();
            emp1.Dock = DockStyle.Fill;
            gunaCusGraPanel2LayerRow2.Controls.Add(emp1);
        }

        private void btnMenuUsers_Click(object sender, EventArgs e)
        {
            LoadImageIntoPictureBox("Users.png");
            getbtnMenuName.Text = "Manage Users";
            gunaCusGraPanel2LayerRow2.Controls.Clear();

            UsersController users = new UsersController();
            users.Dock = DockStyle.Fill;
            gunaCusGraPanel2LayerRow2.Controls.Add(users);
        }

        private void btnMenuExpenses_Click(object sender, EventArgs e)
        {
            LoadImageIntoPictureBox("Expenses.png");
            getbtnMenuName.Text = "Manage Expenses";
            gunaCusGraPanel2LayerRow2.Controls.Clear();

            ExpensesController exp1 = new ExpensesController();
            exp1.Dock = DockStyle.Fill;
            gunaCusGraPanel2LayerRow2.Controls.Add(exp1);
        }

    

        private void getMenuImage_Click(object sender, EventArgs e)
        {

        }
    }
}
