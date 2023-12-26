using RetailPOSSystem.UI.Models;
using RetailPOSSystem.UI.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RetailPOSSystem.UI.Forms.AdminPanelUserController
{
    public partial class ExpensesController : UserControl
    {
        public ExpensesController()
        {
            InitializeComponent();
            AdjustCellSpacing();
        }

        private void AdjustCellSpacing()
        {
            int rowHeight = 30; // Adjust this as per your design
            int verticalPadding = 10; // Spacing between cells

            dgv2AdminExpenseTable.RowTemplate.Height = rowHeight + verticalPadding;
            dgv2AdminExpenseTable.BackgroundColor = this.BackColor; // Set the DataGridView's background color to match the form's background

            // Set padding for each cell
            foreach (DataGridViewColumn col in dgv2AdminExpenseTable.Columns)
            {
                col.DefaultCellStyle.Padding = new Padding(0, verticalPadding / 2, 0, verticalPadding / 2);
            }
        }

        private void ExpensesController_Load(object sender, EventArgs e)
        {
            LoadExpenseData();

        }

        private void LoadExpenseData()
        {

            ExpenseRepo expenseRepo = new ExpenseRepo();
            var expenses = expenseRepo.GetAllExpenses();
            dgv2AdminExpenseTable.DataSource = expenses;
            dgv2AdminExpenseTable.ClearSelection();

            

        }

        private void OpenEditExpenseForm(int expenseId)
        {
            EditExpensesForm editForm = new EditExpensesForm(expenseId);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                RefreshDataGridView();
            }
        }

        private void ConfirmAndDeleteExpense(int expenseId)
        {
            if (MessageBox.Show("Are you sure you want to delete this expense?", "Confirmation", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                ExpenseRepo repo = new ExpenseRepo();
                if (repo.DeleteExpense(expenseId))
                {
                    MessageBox.Show("Expense deleted successfully.");
                    RefreshDataGridView();
                }
                else
                {
                    MessageBox.Show("Error in deleting expense.");
                }
            }
        }

        private void RefreshDataGridView()
        {
            ExpenseRepo repo = new ExpenseRepo();
            dgv2AdminExpenseTable.DataSource = repo.GetAllExpenses();
        }


        private void dgv2AdminExpenseTable_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgv2AdminExpenseTable.ClearSelection();
        }

        private void btnAddExpense_Click(object sender, EventArgs e)
        {
            AddExpensesForm addForm = new AddExpensesForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                RefreshDataGridView();
            }
        }

        private void btnDeleteExpense_Click(object sender, EventArgs e)
        {
            if (dgv2AdminExpenseTable.SelectedRows.Count > 0)
            {
                int rowIndex = dgv2AdminExpenseTable.SelectedRows[0].Index;
                if (rowIndex >= 0) // Ensure the selected row index is valid
                {
                    int expenseId = Convert.ToInt32(dgv2AdminExpenseTable.Rows[rowIndex].Cells["dgv3ExpenseID"].Value);
                    ConfirmAndDeleteExpense(expenseId);
                }
            }
            else
            {
                MessageBox.Show("Please select an expense to delete.");
            }

        }

        private void dgv2AdminExpenseTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) return;

            if (e.ColumnIndex == dgv2AdminExpenseTable.Columns["EditColumn"].Index)
            {
                int expenseId = Convert.ToInt32(dgv2AdminExpenseTable.Rows[e.RowIndex].Cells["dgv3ExpenseID"].Value);
                OpenEditExpenseForm(expenseId);
            }
            else if (e.ColumnIndex == dgv2AdminExpenseTable.Columns["DeleteColumn"].Index)
            {
                int expenseId = Convert.ToInt32(dgv2AdminExpenseTable.Rows[e.RowIndex].Cells["dgv3ExpenseID"].Value);
                ConfirmAndDeleteExpense(expenseId);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchQuery = txtSearch.Text;
            ExpenseRepo repo = new ExpenseRepo();
            List<ExpenseModel> searchResults;

            if (string.IsNullOrWhiteSpace(searchQuery))
            {
                searchResults = repo.GetAllExpenses();
                lblSearchCount.Text = "0"; // Reset the count when the search query is cleared
            }
            else if (IsDate(searchQuery, out DateTime searchDate) && IsSqlDateRangeValid(searchDate))
            {
                searchResults = repo.SearchExpensesByDate(searchDate);
                lblSearchCount.Text = searchResults.Count.ToString();
            }
            else
            {
                searchResults = repo.SearchExpensesByExpenseName(searchQuery);
                lblSearchCount.Text = searchResults.Count.ToString();
            }

            var bindingList = new BindingList<ExpenseModel>(searchResults);
            var source = new BindingSource(bindingList, null);
            dgv2AdminExpenseTable.DataSource = source;
        }

        private bool IsDate(string input, out DateTime date)
        {
            return DateTime.TryParse(input, out date);
        }

        private bool IsSqlDateRangeValid(DateTime date)
        {
            return date >= (DateTime)SqlDateTime.MinValue && date <= (DateTime)SqlDateTime.MaxValue;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadExpenseData();
            lblSearchCount.Text = "0"; // Reset search count on refresh
            txtSearch.Text = string.Empty; // Clear search query on refresh
        }
    }
}
