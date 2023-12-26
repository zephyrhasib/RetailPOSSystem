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
    public partial class EditEmployeeForm : Form
    {
        private int employeeId;
        private EmployeeRepository employeeRepo;
        public EditEmployeeForm(int employeeId)
        {
            InitializeComponent();
            this.employeeId = employeeId;
            employeeRepo = new EmployeeRepository();
            LoadEmployeeData();
        }
        private void LoadEmployeeData()
        {
            var employee = employeeRepo.GetEmployeeById(employeeId);
            if (employee != null)
            {
                // Populate fields
                txtFirstName.Text = employee.FirstName;
                txtLastName.Text = employee.LastName;
                txtEmail.Text = employee.Email;
                txtPhone.Text = employee.Phone;
                txtAddress.Text = employee.Address;
                datePickerBirthdate.Value = employee.Birthdate;
                txtNID.Text = employee.NID;
                comboGender.SelectedItem = employee.Gender;
                txtCurrentCity.Text = employee.CurrentCity;
                txtHomeTown.Text = employee.HomeTown;
                txtDivision.Text = employee.Division;
                txtSalary.Text = employee.Salary.ToString();
                datePickerJoinDate.Value = employee.JoinDate;
                comboEmployeeType.SelectedItem = employee.EmployeeType;
            }
        }

        private void EditEmployeeForm_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (!ValidationHelper.IsValidString(txtFirstName.Text) ||
                !ValidationHelper.IsValidString(txtLastName.Text) ||
                !ValidationHelper.IsValidString(txtEmail.Text) ||
                !ValidationHelper.IsValidString(txtPhone.Text) ||
                !ValidationHelper.IsValidDecimal(txtSalary.Text) ||
                comboGender.SelectedItem == null || // Check if any gender is selected
                comboEmployeeType.SelectedItem == null) // Check if any employee type is selected
            {
                MessageBox.Show("Please enter valid employee details and make sure all fields are filled.");
                return;
            }
            EmployeeModel updatedEmployee = new EmployeeModel
            {
                EmployeeID = employeeId,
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
                Salary = Convert.ToDecimal(txtSalary.Text),
                JoinDate = datePickerJoinDate.Value,
                EmployeeType = comboEmployeeType.SelectedItem.ToString()
            };

            if (employeeRepo.UpdateEmployee(updatedEmployee))
            {
                MessageBox.Show("Employee updated successfully.");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Error updating employee.");
            }
        }
    }
}
