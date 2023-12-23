using RetailPOSSystem.UI.Controllers;
using RetailPOSSystem.UI.Helpers;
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
    public partial class LoginForm : Form
    {
        private UserController userController;
        private StoreInfoRepository storeInfoRepository;
        public LoginForm()
        {
            InitializeComponent();
            userController = new UserController();
            storeInfoRepository = new StoreInfoRepository();
            LoadStoreInfo();
            LoadImageIntoPictureBox();
        }

        private void LoadImageIntoPictureBox()
        {
            try
            {
                string imagePath = Path.Combine(Application.StartupPath, "Resources", "QuickMartLogo.png");
                pictureBox1.Image = Image.FromFile(imagePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading image: " + ex.Message);
            }
        }
        private void LoadStoreInfo()
        {
            var storeInfo = storeInfoRepository.GetStoreName();
            if (storeInfo != null)
            {
                lblStoreName.Text = storeInfo.StoreName; // Assuming you have a Label named lblStoreName
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            chkRememberMe.Checked = Properties.Settings.Default.RememberMe;
            if (chkRememberMe.Checked)
            {
                txtUsername.Text = Properties.Settings.Default.Username;
            }

        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            if (!ValidationHelper.IsValidUsername(username))
            {
                MessageBox.Show("Please enter a valid username.");
                return;
            }

            if (!ValidationHelper.IsValidPassword(password))
            {
                MessageBox.Show("Please enter a valid password.");
                return;
            }

            var user = userController.Login(username, password);
            if (user != null)
            {

                // Login successful, save settings if Remember Me is checked
                Properties.Settings.Default.RememberMe = chkRememberMe.Checked;
                Properties.Settings.Default.Username = chkRememberMe.Checked ? username : "";
                Properties.Settings.Default.Save();
                // Login successful, redirect based on role
                switch (user.Role.ToLower())
                {
                    case "admin":
                        AdminDashboard adminDashboard = new AdminDashboard();
                        adminDashboard.UserName = user.Name;
                        adminDashboard.UserRole = user.Role;
                        adminDashboard.Show();
                        this.Hide();
                        break;
                    case "manager":
                        ManagerDashboard managerDashboard = new ManagerDashboard();
                        managerDashboard.Show();
                        this.Hide();
                        break;
                    case "cashier":
                        CashierDashboard cashierDashboard = new CashierDashboard();
                        cashierDashboard.Show();
                        this.Hide();
                        break;
                    default:
                        MessageBox.Show("Invalid user role.");
                        break;
                }
            }
            else
            {
                // Login failed
                MessageBox.Show("Invalid username or password.");
            }
        }
        private void lblForgetPassword_MouseHover(object sender, EventArgs e)
        {
            this.lblForgetPassword.ForeColor = Color.FromArgb(55, 148, 247);
        }

        private void lblForgetPassword_MouseLeave(object sender, EventArgs e)
        {
            this.lblForgetPassword.ForeColor = Color.FromArgb(0,0,0);
        }

        private void lblForgetPassword_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Forgot password functionality not implemented.");
        }

        private void guna2GradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
