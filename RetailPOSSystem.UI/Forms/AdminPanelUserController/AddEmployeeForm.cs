using RetailPOSSystem.UI.Helpers;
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
    public partial class AddEmployeeForm : Form
    {
        private EmployeeRepository employeeRepo;
        public AddEmployeeForm()
        {
            InitializeComponent();
            employeeRepo = new EmployeeRepository();
        }

        private void AddEmployeeForm_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateEmployeeData())
            {
                MessageBox.Show("Please correct all errors before saving.");
                return;
            }

            EmployeeModel newEmployee = new EmployeeModel
            {
                FirstName = txtFirstName.Text,
                LastName = txtLastName.Text,
                Email = txtEmail.Text,
                Phone = txtPhone.Text,
                Address = txtAddress.Text,
                Birthdate = datePickerBirthdate.Value,
                NID = txtNID.Text,
                Gender = comboGender.SelectedItem.ToString(),
                CurrentCity = txtCurrentCity.Text,
                HomeTown = txtHomeTown.Text,
                Division = txtDivision.Text,
                Salary = decimal.Parse(txtSalary.Text),
                JoinDate = DateTime.Now, 
                EmployeeType = comboEmployeeType.SelectedItem.ToString()
            };

            if (employeeRepo.AddEmployee(newEmployee))
            {
                MessageBox.Show("Employee added successfully.");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Error adding new employee.");
            }
        }

        private bool ValidateEmployeeData()
        {
            bool isValid = true;

            
            isValid &= ValidationHelper.IsValidString(txtFirstName.Text);
            isValid &= ValidationHelper.IsValidString(txtLastName.Text);
            isValid &= ValidationHelper.IsValidEmail(txtEmail.Text);
            isValid &= ValidationHelper.IsValidString(txtPhone.Text);
            

            
            isValid &= comboGender.SelectedItem != null; 
            isValid &= comboEmployeeType.SelectedItem != null; 

           
            isValid &= datePickerBirthdate.Value != default(DateTime); 
                                                                       

            return isValid;
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void txtSalary_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
