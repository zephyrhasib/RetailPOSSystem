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
    public partial class EditExpensesForm : Form
    {
        private int ExpenseId { get; set; }
        public EditExpensesForm(int expenseId)
        {
            InitializeComponent();
            ExpenseId = expenseId;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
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

            ExpenseModel updatedExpense = new ExpenseModel
            {
                ExpenseID = this.ExpenseId,
                ExpenseName = txtExpenseName.Text,
                Amount = decimal.Parse(txtAmount.Text),
                ExpenseDate = datePickerExpenseDate.Value
            };

            ExpenseRepo repo = new ExpenseRepo();
            if (repo.UpdateExpense(updatedExpense))
            {
                MessageBox.Show("Expense updated successfully.");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Error updating expense.");
            }
        }

        private void EditExpensesForm_Load(object sender, EventArgs e)
        {
            ExpenseRepo repo = new ExpenseRepo();
            ExpenseModel expense = repo.GetExpense(ExpenseId);

            if (expense != null)
            {
                txtExpenseName.Text = expense.ExpenseName;
                txtAmount.Text = expense.Amount.ToString();
                datePickerExpenseDate.Value = expense.ExpenseDate;
            }
            else
            {
                MessageBox.Show("Expense not found.");
                this.Close();
            }
        }
    }
}
