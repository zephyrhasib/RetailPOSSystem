namespace RetailPOSSystem.UI.Forms.AdminPanelUserController
{
    partial class EmployeeController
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
            this.dgv5AdminEmployeeTable = new Guna.UI2.WinForms.Guna2DataGridView();
            this.dgv5EmployeeID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv5FirstName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv5LastName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv5Email = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv5Phone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv5Address = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv5Birthdate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv5NID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv5Gender = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv5CurrentCity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv5HomeTown = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv5Division = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv5Salary = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv5JoinDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv5EmployeeType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EditColumn = new System.Windows.Forms.DataGridViewImageColumn();
            this.DeleteColumn = new System.Windows.Forms.DataGridViewImageColumn();
            this.employeesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.retailPOSDBDataSet5 = new RetailPOSSystem.UI.RetailPOSDBDataSet5();
            this.guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
            this.btnAssignCredentials = new Guna.UI2.WinForms.Guna2Button();
            this.btnRefresh = new Guna.UI2.WinForms.Guna2Button();
            this.lblSearchCount = new System.Windows.Forms.Label();
            this.txtSearch = new Guna.UI2.WinForms.Guna2TextBox();
            this.btndeleteEmployee = new Guna.UI2.WinForms.Guna2Button();
            this.btnAddEmployee = new Guna.UI2.WinForms.Guna2Button();
            this.employeesTableAdapter = new RetailPOSSystem.UI.RetailPOSDBDataSet5TableAdapters.EmployeesTableAdapter();
            this.dataGridViewImageColumn1 = new System.Windows.Forms.DataGridViewImageColumn();
            this.dataGridViewImageColumn2 = new System.Windows.Forms.DataGridViewImageColumn();
            this.tableLayoutPanel1.SuspendLayout();
            this.guna2Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv5AdminEmployeeTable)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.employeesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.retailPOSDBDataSet5)).BeginInit();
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
            this.guna2Panel1.Controls.Add(this.dgv5AdminEmployeeTable);
            this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Panel1.Location = new System.Drawing.Point(3, 68);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(1165, 695);
            this.guna2Panel1.TabIndex = 0;
            // 
            // dgv5AdminEmployeeTable
            // 
            this.dgv5AdminEmployeeTable.AllowUserToAddRows = false;
            this.dgv5AdminEmployeeTable.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgv5AdminEmployeeTable.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv5AdminEmployeeTable.AutoGenerateColumns = false;
            this.dgv5AdminEmployeeTable.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.dgv5AdminEmployeeTable.BackgroundColor = System.Drawing.Color.Gray;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.DodgerBlue;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.RoyalBlue;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv5AdminEmployeeTable.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgv5AdminEmployeeTable.ColumnHeadersHeight = 40;
            this.dgv5AdminEmployeeTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgv5AdminEmployeeTable.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgv5EmployeeID,
            this.dgv5FirstName,
            this.dgv5LastName,
            this.dgv5Email,
            this.dgv5Phone,
            this.dgv5Address,
            this.dgv5Birthdate,
            this.dgv5NID,
            this.dgv5Gender,
            this.dgv5CurrentCity,
            this.dgv5HomeTown,
            this.dgv5Division,
            this.dgv5Salary,
            this.dgv5JoinDate,
            this.dgv5EmployeeType,
            this.EditColumn,
            this.DeleteColumn});
            this.dgv5AdminEmployeeTable.DataSource = this.employeesBindingSource;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv5AdminEmployeeTable.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgv5AdminEmployeeTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv5AdminEmployeeTable.GridColor = System.Drawing.Color.Black;
            this.dgv5AdminEmployeeTable.Location = new System.Drawing.Point(0, 0);
            this.dgv5AdminEmployeeTable.Name = "dgv5AdminEmployeeTable";
            this.dgv5AdminEmployeeTable.ReadOnly = true;
            this.dgv5AdminEmployeeTable.RowHeadersVisible = false;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.LightSteelBlue;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            this.dgv5AdminEmployeeTable.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgv5AdminEmployeeTable.Size = new System.Drawing.Size(1165, 695);
            this.dgv5AdminEmployeeTable.TabIndex = 0;
            this.dgv5AdminEmployeeTable.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgv5AdminEmployeeTable.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgv5AdminEmployeeTable.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgv5AdminEmployeeTable.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgv5AdminEmployeeTable.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgv5AdminEmployeeTable.ThemeStyle.BackColor = System.Drawing.Color.Gray;
            this.dgv5AdminEmployeeTable.ThemeStyle.GridColor = System.Drawing.Color.Black;
            this.dgv5AdminEmployeeTable.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgv5AdminEmployeeTable.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgv5AdminEmployeeTable.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgv5AdminEmployeeTable.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgv5AdminEmployeeTable.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgv5AdminEmployeeTable.ThemeStyle.HeaderStyle.Height = 40;
            this.dgv5AdminEmployeeTable.ThemeStyle.ReadOnly = true;
            this.dgv5AdminEmployeeTable.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgv5AdminEmployeeTable.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv5AdminEmployeeTable.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgv5AdminEmployeeTable.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgv5AdminEmployeeTable.ThemeStyle.RowsStyle.Height = 22;
            this.dgv5AdminEmployeeTable.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgv5AdminEmployeeTable.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgv5AdminEmployeeTable.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv5AdminEmployeeTable_CellContentClick);
            this.dgv5AdminEmployeeTable.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgv5AdminEmployeeTable_DataBindingComplete);
            // 
            // dgv5EmployeeID
            // 
            this.dgv5EmployeeID.DataPropertyName = "EmployeeID";
            this.dgv5EmployeeID.FillWeight = 5F;
            this.dgv5EmployeeID.HeaderText = "EmployeeID";
            this.dgv5EmployeeID.Name = "dgv5EmployeeID";
            this.dgv5EmployeeID.ReadOnly = true;
            this.dgv5EmployeeID.Width = 87;
            // 
            // dgv5FirstName
            // 
            this.dgv5FirstName.DataPropertyName = "FirstName";
            this.dgv5FirstName.HeaderText = "FirstName";
            this.dgv5FirstName.Name = "dgv5FirstName";
            this.dgv5FirstName.ReadOnly = true;
            this.dgv5FirstName.Width = 77;
            // 
            // dgv5LastName
            // 
            this.dgv5LastName.DataPropertyName = "LastName";
            this.dgv5LastName.HeaderText = "LastName";
            this.dgv5LastName.Name = "dgv5LastName";
            this.dgv5LastName.ReadOnly = true;
            this.dgv5LastName.Width = 78;
            // 
            // dgv5Email
            // 
            this.dgv5Email.DataPropertyName = "Email";
            this.dgv5Email.HeaderText = "Email";
            this.dgv5Email.Name = "dgv5Email";
            this.dgv5Email.ReadOnly = true;
            this.dgv5Email.Width = 55;
            // 
            // dgv5Phone
            // 
            this.dgv5Phone.DataPropertyName = "Phone";
            this.dgv5Phone.HeaderText = "Phone";
            this.dgv5Phone.Name = "dgv5Phone";
            this.dgv5Phone.ReadOnly = true;
            this.dgv5Phone.Width = 61;
            // 
            // dgv5Address
            // 
            this.dgv5Address.DataPropertyName = "Address";
            this.dgv5Address.HeaderText = "Address";
            this.dgv5Address.Name = "dgv5Address";
            this.dgv5Address.ReadOnly = true;
            this.dgv5Address.Width = 68;
            // 
            // dgv5Birthdate
            // 
            this.dgv5Birthdate.DataPropertyName = "Birthdate";
            this.dgv5Birthdate.HeaderText = "Birthdate";
            this.dgv5Birthdate.Name = "dgv5Birthdate";
            this.dgv5Birthdate.ReadOnly = true;
            this.dgv5Birthdate.Width = 72;
            // 
            // dgv5NID
            // 
            this.dgv5NID.DataPropertyName = "NID";
            this.dgv5NID.HeaderText = "NID";
            this.dgv5NID.Name = "dgv5NID";
            this.dgv5NID.ReadOnly = true;
            this.dgv5NID.Width = 49;
            // 
            // dgv5Gender
            // 
            this.dgv5Gender.DataPropertyName = "Gender";
            this.dgv5Gender.HeaderText = "Gender";
            this.dgv5Gender.Name = "dgv5Gender";
            this.dgv5Gender.ReadOnly = true;
            this.dgv5Gender.Width = 65;
            // 
            // dgv5CurrentCity
            // 
            this.dgv5CurrentCity.DataPropertyName = "CurrentCity";
            this.dgv5CurrentCity.HeaderText = "CurrentCity";
            this.dgv5CurrentCity.Name = "dgv5CurrentCity";
            this.dgv5CurrentCity.ReadOnly = true;
            this.dgv5CurrentCity.Width = 81;
            // 
            // dgv5HomeTown
            // 
            this.dgv5HomeTown.DataPropertyName = "HomeTown";
            this.dgv5HomeTown.HeaderText = "HomeTown";
            this.dgv5HomeTown.Name = "dgv5HomeTown";
            this.dgv5HomeTown.ReadOnly = true;
            this.dgv5HomeTown.Width = 85;
            // 
            // dgv5Division
            // 
            this.dgv5Division.DataPropertyName = "Division";
            this.dgv5Division.HeaderText = "Division";
            this.dgv5Division.Name = "dgv5Division";
            this.dgv5Division.ReadOnly = true;
            this.dgv5Division.Width = 67;
            // 
            // dgv5Salary
            // 
            this.dgv5Salary.DataPropertyName = "Salary";
            this.dgv5Salary.HeaderText = "Salary";
            this.dgv5Salary.Name = "dgv5Salary";
            this.dgv5Salary.ReadOnly = true;
            this.dgv5Salary.Width = 59;
            // 
            // dgv5JoinDate
            // 
            this.dgv5JoinDate.DataPropertyName = "JoinDate";
            this.dgv5JoinDate.HeaderText = "JoinDate";
            this.dgv5JoinDate.Name = "dgv5JoinDate";
            this.dgv5JoinDate.ReadOnly = true;
            this.dgv5JoinDate.Width = 72;
            // 
            // dgv5EmployeeType
            // 
            this.dgv5EmployeeType.DataPropertyName = "EmployeeType";
            this.dgv5EmployeeType.HeaderText = "EmployeeType";
            this.dgv5EmployeeType.Name = "dgv5EmployeeType";
            this.dgv5EmployeeType.ReadOnly = true;
            // 
            // EditColumn
            // 
            this.EditColumn.FillWeight = 10F;
            this.EditColumn.HeaderText = "Edit";
            this.EditColumn.Image = global::RetailPOSSystem.UI.Properties.Resources.Edit_fill;
            this.EditColumn.Name = "EditColumn";
            this.EditColumn.ReadOnly = true;
            this.EditColumn.Width = 29;
            // 
            // DeleteColumn
            // 
            this.DeleteColumn.FillWeight = 10F;
            this.DeleteColumn.HeaderText = "Delete";
            this.DeleteColumn.Image = global::RetailPOSSystem.UI.Properties.Resources.Trash;
            this.DeleteColumn.Name = "DeleteColumn";
            this.DeleteColumn.ReadOnly = true;
            this.DeleteColumn.Width = 42;
            // 
            // employeesBindingSource
            // 
            this.employeesBindingSource.DataMember = "Employees";
            this.employeesBindingSource.DataSource = this.retailPOSDBDataSet5;
            // 
            // retailPOSDBDataSet5
            // 
            this.retailPOSDBDataSet5.DataSetName = "RetailPOSDBDataSet5";
            this.retailPOSDBDataSet5.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // guna2Panel2
            // 
            this.guna2Panel2.Controls.Add(this.btnAssignCredentials);
            this.guna2Panel2.Controls.Add(this.btnRefresh);
            this.guna2Panel2.Controls.Add(this.lblSearchCount);
            this.guna2Panel2.Controls.Add(this.txtSearch);
            this.guna2Panel2.Controls.Add(this.btndeleteEmployee);
            this.guna2Panel2.Controls.Add(this.btnAddEmployee);
            this.guna2Panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Panel2.FillColor = System.Drawing.Color.White;
            this.guna2Panel2.Location = new System.Drawing.Point(3, 3);
            this.guna2Panel2.Name = "guna2Panel2";
            this.guna2Panel2.Size = new System.Drawing.Size(1165, 59);
            this.guna2Panel2.TabIndex = 1;
            this.guna2Panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.guna2Panel2_Paint);
            // 
            // btnAssignCredentials
            // 
            this.btnAssignCredentials.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAssignCredentials.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAssignCredentials.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAssignCredentials.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAssignCredentials.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAssignCredentials.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAssignCredentials.ForeColor = System.Drawing.Color.White;
            this.btnAssignCredentials.Location = new System.Drawing.Point(1036, 12);
            this.btnAssignCredentials.Name = "btnAssignCredentials";
            this.btnAssignCredentials.Size = new System.Drawing.Size(126, 37);
            this.btnAssignCredentials.TabIndex = 5;
            this.btnAssignCredentials.Text = "Assign Credentials";
            this.btnAssignCredentials.Click += new System.EventHandler(this.btnAssignCredentials_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnRefresh.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnRefresh.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnRefresh.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(459, 12);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(113, 37);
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
            // btndeleteEmployee
            // 
            this.btndeleteEmployee.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btndeleteEmployee.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btndeleteEmployee.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btndeleteEmployee.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btndeleteEmployee.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btndeleteEmployee.ForeColor = System.Drawing.Color.White;
            this.btndeleteEmployee.Location = new System.Drawing.Point(325, 12);
            this.btndeleteEmployee.Name = "btndeleteEmployee";
            this.btndeleteEmployee.Size = new System.Drawing.Size(128, 36);
            this.btndeleteEmployee.TabIndex = 1;
            this.btndeleteEmployee.Text = "Delete Employee";
            this.btndeleteEmployee.Click += new System.EventHandler(this.btndeleteEmployee_Click);
            // 
            // btnAddEmployee
            // 
            this.btnAddEmployee.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAddEmployee.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAddEmployee.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAddEmployee.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAddEmployee.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAddEmployee.ForeColor = System.Drawing.Color.White;
            this.btnAddEmployee.Location = new System.Drawing.Point(185, 12);
            this.btnAddEmployee.Name = "btnAddEmployee";
            this.btnAddEmployee.Size = new System.Drawing.Size(134, 36);
            this.btnAddEmployee.TabIndex = 0;
            this.btnAddEmployee.Text = "Add New Employee";
            this.btnAddEmployee.Click += new System.EventHandler(this.btnAddEmployee_Click);
            // 
            // employeesTableAdapter
            // 
            this.employeesTableAdapter.ClearBeforeFill = true;
            // 
            // dataGridViewImageColumn1
            // 
            this.dataGridViewImageColumn1.FillWeight = 9.103413F;
            this.dataGridViewImageColumn1.HeaderText = "Edit";
            this.dataGridViewImageColumn1.Image = global::RetailPOSSystem.UI.Properties.Resources.Edit_fill;
            this.dataGridViewImageColumn1.Name = "dataGridViewImageColumn1";
            this.dataGridViewImageColumn1.Width = 76;
            // 
            // dataGridViewImageColumn2
            // 
            this.dataGridViewImageColumn2.FillWeight = 9.103413F;
            this.dataGridViewImageColumn2.HeaderText = "Delete";
            this.dataGridViewImageColumn2.Image = global::RetailPOSSystem.UI.Properties.Resources.Trash;
            this.dataGridViewImageColumn2.Name = "dataGridViewImageColumn2";
            this.dataGridViewImageColumn2.Width = 77;
            // 
            // EmployeeController
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.tableLayoutPanel1);
            this.MinimumSize = new System.Drawing.Size(1171, 766);
            this.Name = "EmployeeController";
            this.Size = new System.Drawing.Size(1171, 766);
            this.Load += new System.EventHandler(this.EmployeeController_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.guna2Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv5AdminEmployeeTable)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.employeesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.retailPOSDBDataSet5)).EndInit();
            this.guna2Panel2.ResumeLayout(false);
            this.guna2Panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2DataGridView dgv5AdminEmployeeTable;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel2;
        private Guna.UI2.WinForms.Guna2Button btndeleteEmployee;
        private Guna.UI2.WinForms.Guna2Button btnAddEmployee;
        private System.Windows.Forms.Label lblSearchCount;
        private Guna.UI2.WinForms.Guna2TextBox txtSearch;
        private System.Windows.Forms.DataGridViewImageColumn dataGridViewImageColumn1;
        private System.Windows.Forms.DataGridViewImageColumn dataGridViewImageColumn2;
        private System.Windows.Forms.BindingSource employeesBindingSource;
        private RetailPOSDBDataSet5 retailPOSDBDataSet5;
        private RetailPOSDBDataSet5TableAdapters.EmployeesTableAdapter employeesTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgv5EmployeeID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgv5FirstName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgv5LastName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgv5Email;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgv5Phone;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgv5Address;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgv5Birthdate;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgv5NID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgv5Gender;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgv5CurrentCity;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgv5HomeTown;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgv5Division;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgv5Salary;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgv5JoinDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgv5EmployeeType;
        private System.Windows.Forms.DataGridViewImageColumn EditColumn;
        private System.Windows.Forms.DataGridViewImageColumn DeleteColumn;
        private Guna.UI2.WinForms.Guna2Button btnRefresh;
        private Guna.UI2.WinForms.Guna2Button btnAssignCredentials;
    }
}
