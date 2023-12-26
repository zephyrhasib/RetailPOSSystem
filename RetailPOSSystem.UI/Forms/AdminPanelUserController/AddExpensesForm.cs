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
    public partial class AddExpensesForm : Form
    {
        public AddExpensesForm()
        {
            InitializeComponent();
        }

        private void AddExpensesForm_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (!ValidationHelper.IsValidString(txtExpenseName.Text))
            {
                MessageBox.Show("Please enter a valid expense name.");
                return;
            }

            if (!ValidationHelper.IsValidDecimal(txtAmount.Text))
            {
                MessageBox.Show("Please enter a valid amount.");
                return;
            }

            // Create new expense model
            ExpenseModel newExpense = new ExpenseModel
            {
                ExpenseName = txtExpenseName.Text,
                Amount = decimal.Parse(txtAmount.Text),
                ExpenseDate = datePickerExpenseDate.Value
            };

            // Save to database
            ExpenseRepo repo = new ExpenseRepo();
            if (repo.AddExpense(newExpense))
            {
                MessageBox.Show("Expense added successfully.");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Error adding expense.");
            }
        }
    }
}
