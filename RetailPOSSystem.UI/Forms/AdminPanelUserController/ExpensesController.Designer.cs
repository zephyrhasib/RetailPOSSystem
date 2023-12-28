namespace RetailPOSSystem.UI.Forms.AdminPanelUserController
{
    partial class ExpensesController
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.dgv2AdminExpenseTable = new Guna.UI2.WinForms.Guna2DataGridView();
            this.dgv3ExpenseID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv3ExpenseName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv3Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv3ExpenseDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EditColumn = new System.Windows.Forms.DataGridViewImageColumn();
            this.DeleteColumn = new System.Windows.Forms.DataGridViewImageColumn();
            this.expensesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.retailPOSDBDataSet3 = new RetailPOSSystem.UI.RetailPOSDBDataSet3();
            this.guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
            this.btnAllocateSalary = new Guna.UI2.WinForms.Guna2Button();
            this.btnRefresh = new Guna.UI2.WinForms.Guna2Button();
            this.lblSearchCount = new System.Windows.Forms.Label();
            this.txtSearch = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnDeleteExpense = new Guna.UI2.WinForms.Guna2Button();
            this.btnAddExpense = new Guna.UI2.WinForms.Guna2Button();
            this.expensesTableAdapter = new RetailPOSSystem.UI.RetailPOSDBDataSet3TableAdapters.ExpensesTableAdapter();
            this.dataGridViewImageColumn1 = new System.Windows.Forms.DataGridViewImageColumn();
            this.dataGridViewImageColumn2 = new System.Windows.Forms.DataGridViewImageColumn();
            this.tableLayoutPanel1.SuspendLayout();
            this.guna2Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv2AdminExpenseTable)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.expensesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.retailPOSDBDataSet3)).BeginInit();
            this.guna2Panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.AutoSize = true;
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.guna2Panel1, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.guna2Panel2, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 65F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1171, 766);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.Controls.Add(this.dgv2AdminExpenseTable);
            this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Panel1.Location = new System.Drawing.Point(3, 68);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(1165, 695);
            this.guna2Panel1.TabIndex = 0;
            // 
            // dgv2AdminExpenseTable
            // 
            this.dgv2AdminExpenseTable.AllowUserToAddRows = false;
            this.dgv2AdminExpenseTable.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgv2AdminExpenseTable.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv2AdminExpenseTable.AutoGenerateColumns = false;
            this.dgv2AdminExpenseTable.BackgroundColor = System.Drawing.Color.Gray;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.DodgerBlue;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.RoyalBlue;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv2AdminExpenseTable.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgv2AdminExpenseTable.ColumnHeadersHeight = 40;
            this.dgv2AdminExpenseTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgv2AdminExpenseTable.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgv3ExpenseID,
            this.dgv3ExpenseName,
            this.dgv3Amount,
            this.dgv3ExpenseDate,
            this.EditColumn,
            this.DeleteColumn});
            this.dgv2AdminExpenseTable.DataSource = this.expensesBindingSource;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv2AdminExpenseTable.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgv2AdminExpenseTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv2AdminExpenseTable.GridColor = System.Drawing.Color.Black;
            this.dgv2AdminExpenseTable.Location = new System.Drawing.Point(0, 0);
            this.dgv2AdminExpenseTable.Name = "dgv2AdminExpenseTable";
            this.dgv2AdminExpenseTable.ReadOnly = true;
            this.dgv2AdminExpenseTable.RowHeadersVisible = false;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.LightSteelBlue;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            this.dgv2AdminExpenseTable.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgv2AdminExpenseTable.Size = new System.Drawing.Size(1165, 695);
            this.dgv2AdminExpenseTable.TabIndex = 0;
            this.dgv2AdminExpenseTable.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgv2AdminExpenseTable.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgv2AdminExpenseTable.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgv2AdminExpenseTable.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgv2AdminExpenseTable.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgv2AdminExpenseTable.ThemeStyle.BackColor = System.Drawing.Color.Gray;
            this.dgv2AdminExpenseTable.ThemeStyle.GridColor = System.Drawing.Color.Black;
            this.dgv2AdminExpenseTable.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgv2AdminExpenseTable.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgv2AdminExpenseTable.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgv2AdminExpenseTable.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgv2AdminExpenseTable.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgv2AdminExpenseTable.ThemeStyle.HeaderStyle.Height = 40;
            this.dgv2AdminExpenseTable.ThemeStyle.ReadOnly = true;
            this.dgv2AdminExpenseTable.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgv2AdminExpenseTable.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv2AdminExpenseTable.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgv2AdminExpenseTable.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgv2AdminExpenseTable.ThemeStyle.RowsStyle.Height = 22;
            this.dgv2AdminExpenseTable.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgv2AdminExpenseTable.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgv2AdminExpenseTable.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv2AdminExpenseTable_CellContentClick);
            this.dgv2AdminExpenseTable.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgv2AdminExpenseTable_DataBindingComplete);
            // 
            // dgv3ExpenseID
            // 
            this.dgv3ExpenseID.DataPropertyName = "ExpenseID";
            this.dgv3ExpenseID.FillWeight = 20F;
            this.dgv3ExpenseID.HeaderText = "Expense ID";
            this.dgv3ExpenseID.Name = "dgv3ExpenseID";
            this.dgv3ExpenseID.ReadOnly = true;
            // 
            // dgv3ExpenseName
            // 
            this.dgv3ExpenseName.DataPropertyName = "ExpenseName";
            this.dgv3ExpenseName.FillWeight = 40F;
            this.dgv3ExpenseName.HeaderText = "Expense Name";
            this.dgv3ExpenseName.Name = "dgv3ExpenseName";
            this.dgv3ExpenseName.ReadOnly = true;
            // 
            // dgv3Amount
            // 
            this.dgv3Amount.DataPropertyName = "Amount";
            this.dgv3Amount.FillWeight = 20F;
            this.dgv3Amount.HeaderText = "Amount";
            this.dgv3Amount.Name = "dgv3Amount";
            this.dgv3Amount.ReadOnly = true;
            // 
            // dgv3ExpenseDate
            // 
            this.dgv3ExpenseDate.DataPropertyName = "ExpenseDate";
            this.dgv3ExpenseDate.FillWeight = 30F;
            this.dgv3ExpenseDate.HeaderText = "Expense Date";
            this.dgv3ExpenseDate.Name = "dgv3ExpenseDate";
            this.dgv3ExpenseDate.ReadOnly = true;
            // 
            // EditColumn
            // 
            this.EditColumn.FillWeight = 9.103413F;
            this.EditColumn.HeaderText = "Edit";
            this.EditColumn.Image = global::RetailPOSSystem.UI.Properties.Resources.Edit_fill;
            this.EditColumn.Name = "EditColumn";
            this.EditColumn.ReadOnly = true;
            // 
            // DeleteColumn
            // 
            this.DeleteColumn.FillWeight = 9.103413F;
            this.DeleteColumn.HeaderText = "Delete";
            this.DeleteColumn.Image = global::RetailPOSSystem.UI.Properties.Resources.Trash;
            this.DeleteColumn.Name = "DeleteColumn";
            this.DeleteColumn.ReadOnly = true;
            // 
            // expensesBindingSource
            // 
            this.expensesBindingSource.DataMember = "Expenses";
            this.expensesBindingSource.DataSource = this.retailPOSDBDataSet3;
            // 
            // retailPOSDBDataSet3
            // 
            this.retailPOSDBDataSet3.DataSetName = "RetailPOSDBDataSet3";
            this.retailPOSDBDataSet3.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // guna2Panel2
            // 
            this.guna2Panel2.Controls.Add(this.btnAllocateSalary);
            this.guna2Panel2.Controls.Add(this.btnRefresh);
            this.guna2Panel2.Controls.Add(this.lblSearchCount);
            this.guna2Panel2.Controls.Add(this.txtSearch);
            this.guna2Panel2.Controls.Add(this.btnDeleteExpense);
            this.guna2Panel2.Controls.Add(this.btnAddExpense);
            this.guna2Panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Panel2.FillColor = System.Drawing.Color.White;
            this.guna2Panel2.Location = new System.Drawing.Point(3, 3);
            this.guna2Panel2.Name = "guna2Panel2";
            this.guna2Panel2.Size = new System.Drawing.Size(1165, 59);
            this.guna2Panel2.TabIndex = 1;
            this.guna2Panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.guna2Panel2_Paint);
            // 
            // btnAllocateSalary
            // 
            this.btnAllocateSalary.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAllocateSalary.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAllocateSalary.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAllocateSalary.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAllocateSalary.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAllocateSalary.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAllocateSalary.ForeColor = System.Drawing.Color.White;
            this.btnAllocateSalary.Location = new System.Drawing.Point(1056, 12);
            this.btnAllocateSalary.Name = "btnAllocateSalary";
            this.btnAllocateSalary.Size = new System.Drawing.Size(106, 37);
            this.btnAllocateSalary.TabIndex = 5;
            this.btnAllocateSalary.Text = "Allocate Salary";
            this.btnAllocateSalary.Click += new System.EventHandler(this.btnAllocateSalary_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnRefresh.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnRefresh.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnRefresh.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(443, 12);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(105, 37);
            this.btnRefresh.TabIndex = 4;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // lblSearchCount
            // 
            this.lblSearchCount.AutoSize = true;
            this.lblSearchCount.BackColor = System.Drawing.SystemColors.Control;
            this.lblSearchCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchCount.Location = new System.Drawing.Point(138, 21);
            this.lblSearchCount.Name = "lblSearchCount";
            this.lblSearchCount.Size = new System.Drawing.Size(16, 18);
            this.lblSearchCount.TabIndex = 3;
            this.lblSearchCount.Text = "0";
            // 
            // txtSearch
            // 
            this.txtSearch.BackColor = System.Drawing.Color.White;
            this.txtSearch.BorderColor = System.Drawing.SystemColors.ControlDarkDark;
            this.txtSearch.BorderRadius = 18;
            this.txtSearch.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSearch.DefaultText = "";
            this.txtSearch.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearch.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearch.FillColor = System.Drawing.SystemColors.Control;
            this.txtSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearch.ForeColor = System.Drawing.Color.Black;
            this.txtSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearch.Location = new System.Drawing.Point(14, 12);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PasswordChar = '\0';
            this.txtSearch.PlaceholderForeColor = System.Drawing.SystemColors.Control;
            this.txtSearch.PlaceholderText = "";
            this.txtSearch.SelectedText = "";
            this.txtSearch.Size = new System.Drawing.Size(165, 36);
            this.txtSearch.TabIndex = 2;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // btnDeleteExpense
            // 
            this.btnDeleteExpense.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnDeleteExpense.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnDeleteExpense.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDeleteExpense.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnDeleteExpense.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDeleteExpense.ForeColor = System.Drawing.Color.White;
            this.btnDeleteExpense.Location = new System.Drawing.Point(325, 12);
            this.btnDeleteExpense.Name = "btnDeleteExpense";
            this.btnDeleteExpense.Size = new System.Drawing.Size(112, 36);
            this.btnDeleteExpense.TabIndex = 1;
            this.btnDeleteExpense.Text = "Delete Expense";
            this.btnDeleteExpense.Click += new System.EventHandler(this.btnDeleteExpense_Click);
            // 
            // btnAddExpense
            // 
            this.btnAddExpense.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAddExpense.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAddExpense.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAddExpense.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAddExpense.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAddExpense.ForeColor = System.Drawing.Color.White;
            this.btnAddExpense.Location = new System.Drawing.Point(185, 12);
            this.btnAddExpense.Name = "btnAddExpense";
            this.btnAddExpense.Size = new System.Drawing.Size(134, 36);
            this.btnAddExpense.TabIndex = 0;
            this.btnAddExpense.Text = "Add New Expense";
            this.btnAddExpense.Click += new System.EventHandler(this.btnAddExpense_Click);
            // 
            // expensesTableAdapter
            // 
            this.expensesTableAdapter.ClearBeforeFill = true;
            // 
            // dataGridViewImageColumn1
            // 
            this.dataGridViewImageColumn1.FillWeight = 9.103413F;
            this.dataGridViewImageColumn1.HeaderText = "Edit";
            this.dataGridViewImageColumn1.Image = global::RetailPOSSystem.UI.Properties.Resources.Edit_fill;
            this.dataGridViewImageColumn1.Name = "dataGridViewImageColumn1";
            this.dataGridViewImageColumn1.ReadOnly = true;
            this.dataGridViewImageColumn1.Width = 76;
            // 
            // dataGridViewImageColumn2
            // 
            this.dataGridViewImageColumn2.FillWeight = 9.103413F;
            this.dataGridViewImageColumn2.HeaderText = "Delete";
            this.dataGridViewImageColumn2.Image = global::RetailPOSSystem.UI.Properties.Resources.Trash;
            this.dataGridViewImageColumn2.Name = "dataGridViewImageColumn2";
            this.dataGridViewImageColumn2.ReadOnly = true;
            this.dataGridViewImageColumn2.Width = 77;
            // 
            // ExpensesController
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.tableLayoutPanel1);
            this.MinimumSize = new System.Drawing.Size(1171, 766);
            this.Name = "ExpensesController";
            this.Size = new System.Drawing.Size(1171, 766);
            this.Load += new System.EventHandler(this.ExpensesController_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.guna2Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv2AdminExpenseTable)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.expensesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.retailPOSDBDataSet3)).EndInit();
            this.guna2Panel2.ResumeLayout(false);
            this.guna2Panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2DataGridView dgv2AdminExpenseTable;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel2;
        private Guna.UI2.WinForms.Guna2Button btnDeleteExpense;
        private Guna.UI2.WinForms.Guna2Button btnAddExpense;
        private System.Windows.Forms.Label lblSearchCount;
        private Guna.UI2.WinForms.Guna2TextBox txtSearch;
        private System.Windows.Forms.DataGridViewImageColumn dataGridViewImageColumn1;
        private System.Windows.Forms.DataGridViewImageColumn dataGridViewImageColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgv3ExpenseID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgv3ExpenseName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgv3Amount;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgv3ExpenseDate;
        private System.Windows.Forms.DataGridViewImageColumn EditColumn;
        private System.Windows.Forms.DataGridViewImageColumn DeleteColumn;
        private System.Windows.Forms.BindingSource expensesBindingSource;
        private RetailPOSDBDataSet3 retailPOSDBDataSet3;
        private RetailPOSDBDataSet3TableAdapters.ExpensesTableAdapter expensesTableAdapter;
        private Guna.UI2.WinForms.Guna2Button btnRefresh;
        private Guna.UI2.WinForms.Guna2Button btnAllocateSalary;
    }
}
