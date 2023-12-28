namespace RetailPOSSystem.UI.Forms.AdminPanelUserController
{
    partial class ProductController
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.dgv2AdminProductTable = new Guna.UI2.WinForms.Guna2DataGridView();
            this.dgv2ProductID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv2ProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv2ProductDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv2Price = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv2StockQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EditColumn = new System.Windows.Forms.DataGridViewImageColumn();
            this.DeleteColumn = new System.Windows.Forms.DataGridViewImageColumn();
            this.productsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.retailPOSDBDataSet2 = new RetailPOSSystem.UI.RetailPOSDBDataSet2();
            this.guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
            this.btnRefresh = new Guna.UI2.WinForms.Guna2Button();
            this.lblSearchCount = new System.Windows.Forms.Label();
            this.txtSearch = new Guna.UI2.WinForms.Guna2TextBox();
            this.btndeleteProduct = new Guna.UI2.WinForms.Guna2Button();
            this.btnAddProduct = new Guna.UI2.WinForms.Guna2Button();
            this.productsTableAdapter = new RetailPOSSystem.UI.RetailPOSDBDataSet2TableAdapters.ProductsTableAdapter();
            this.dataGridViewImageColumn1 = new System.Windows.Forms.DataGridViewImageColumn();
            this.dataGridViewImageColumn2 = new System.Windows.Forms.DataGridViewImageColumn();
            this.btnBarcodeAssigner = new Guna.UI2.WinForms.Guna2Button();
            this.btnCategoryAssigner = new Guna.UI2.WinForms.Guna2Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.guna2Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv2AdminProductTable)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.productsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.retailPOSDBDataSet2)).BeginInit();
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
            this.guna2Panel1.Controls.Add(this.dgv2AdminProductTable);
            this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Panel1.Location = new System.Drawing.Point(3, 68);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(1165, 695);
            this.guna2Panel1.TabIndex = 0;
            // 
            // dgv2AdminProductTable
            // 
            this.dgv2AdminProductTable.AllowUserToAddRows = false;
            this.dgv2AdminProductTable.AllowUserToDeleteRows = false;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
            this.dgv2AdminProductTable.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            this.dgv2AdminProductTable.AutoGenerateColumns = false;
            this.dgv2AdminProductTable.BackgroundColor = System.Drawing.Color.Gray;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.DodgerBlue;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.RoyalBlue;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv2AdminProductTable.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgv2AdminProductTable.ColumnHeadersHeight = 40;
            this.dgv2AdminProductTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgv2AdminProductTable.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgv2ProductID,
            this.dgv2ProductName,
            this.dgv2ProductDescription,
            this.dgv2Price,
            this.dgv2StockQuantity,
            this.EditColumn,
            this.DeleteColumn});
            this.dgv2AdminProductTable.DataSource = this.productsBindingSource;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv2AdminProductTable.DefaultCellStyle = dataGridViewCellStyle7;
            this.dgv2AdminProductTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv2AdminProductTable.GridColor = System.Drawing.Color.Black;
            this.dgv2AdminProductTable.Location = new System.Drawing.Point(0, 0);
            this.dgv2AdminProductTable.Name = "dgv2AdminProductTable";
            this.dgv2AdminProductTable.ReadOnly = true;
            this.dgv2AdminProductTable.RowHeadersVisible = false;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.LightSteelBlue;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.Black;
            this.dgv2AdminProductTable.RowsDefaultCellStyle = dataGridViewCellStyle8;
            this.dgv2AdminProductTable.Size = new System.Drawing.Size(1165, 695);
            this.dgv2AdminProductTable.TabIndex = 0;
            this.dgv2AdminProductTable.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgv2AdminProductTable.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgv2AdminProductTable.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgv2AdminProductTable.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgv2AdminProductTable.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgv2AdminProductTable.ThemeStyle.BackColor = System.Drawing.Color.Gray;
            this.dgv2AdminProductTable.ThemeStyle.GridColor = System.Drawing.Color.Black;
            this.dgv2AdminProductTable.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgv2AdminProductTable.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgv2AdminProductTable.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgv2AdminProductTable.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgv2AdminProductTable.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgv2AdminProductTable.ThemeStyle.HeaderStyle.Height = 40;
            this.dgv2AdminProductTable.ThemeStyle.ReadOnly = true;
            this.dgv2AdminProductTable.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgv2AdminProductTable.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv2AdminProductTable.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgv2AdminProductTable.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgv2AdminProductTable.ThemeStyle.RowsStyle.Height = 22;
            this.dgv2AdminProductTable.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgv2AdminProductTable.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgv2AdminProductTable.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv2AdminProductTable_CellContentClick);
            this.dgv2AdminProductTable.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgv2AdminProductTable_DataBindingComplete);
            // 
            // dgv2ProductID
            // 
            this.dgv2ProductID.DataPropertyName = "ProductID";
            this.dgv2ProductID.FillWeight = 15F;
            this.dgv2ProductID.HeaderText = "ID";
            this.dgv2ProductID.Name = "dgv2ProductID";
            this.dgv2ProductID.ReadOnly = true;
            // 
            // dgv2ProductName
            // 
            this.dgv2ProductName.DataPropertyName = "ProductName";
            this.dgv2ProductName.FillWeight = 30F;
            this.dgv2ProductName.HeaderText = "Name";
            this.dgv2ProductName.Name = "dgv2ProductName";
            this.dgv2ProductName.ReadOnly = true;
            // 
            // dgv2ProductDescription
            // 
            this.dgv2ProductDescription.DataPropertyName = "ProductDescription";
            this.dgv2ProductDescription.FillWeight = 45F;
            this.dgv2ProductDescription.HeaderText = "Description";
            this.dgv2ProductDescription.Name = "dgv2ProductDescription";
            this.dgv2ProductDescription.ReadOnly = true;
            // 
            // dgv2Price
            // 
            this.dgv2Price.DataPropertyName = "Price";
            this.dgv2Price.FillWeight = 15F;
            this.dgv2Price.HeaderText = "Price";
            this.dgv2Price.Name = "dgv2Price";
            this.dgv2Price.ReadOnly = true;
            // 
            // dgv2StockQuantity
            // 
            this.dgv2StockQuantity.DataPropertyName = "StockQuantity";
            this.dgv2StockQuantity.FillWeight = 15F;
            this.dgv2StockQuantity.HeaderText = "Stock Quantity";
            this.dgv2StockQuantity.Name = "dgv2StockQuantity";
            this.dgv2StockQuantity.ReadOnly = true;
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
            // productsBindingSource
            // 
            this.productsBindingSource.DataMember = "Products";
            this.productsBindingSource.DataSource = this.retailPOSDBDataSet2;
            // 
            // retailPOSDBDataSet2
            // 
            this.retailPOSDBDataSet2.DataSetName = "RetailPOSDBDataSet2";
            this.retailPOSDBDataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // guna2Panel2
            // 
            this.guna2Panel2.Controls.Add(this.btnCategoryAssigner);
            this.guna2Panel2.Controls.Add(this.btnBarcodeAssigner);
            this.guna2Panel2.Controls.Add(this.btnRefresh);
            this.guna2Panel2.Controls.Add(this.lblSearchCount);
            this.guna2Panel2.Controls.Add(this.txtSearch);
            this.guna2Panel2.Controls.Add(this.btndeleteProduct);
            this.guna2Panel2.Controls.Add(this.btnAddProduct);
            this.guna2Panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Panel2.FillColor = System.Drawing.Color.White;
            this.guna2Panel2.Location = new System.Drawing.Point(3, 3);
            this.guna2Panel2.Name = "guna2Panel2";
            this.guna2Panel2.Size = new System.Drawing.Size(1165, 59);
            this.guna2Panel2.TabIndex = 1;
            this.guna2Panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.guna2Panel2_Paint);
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
            this.btnRefresh.Size = new System.Drawing.Size(114, 37);
            this.btnRefresh.TabIndex = 5;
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
            // btndeleteProduct
            // 
            this.btndeleteProduct.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btndeleteProduct.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btndeleteProduct.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btndeleteProduct.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btndeleteProduct.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btndeleteProduct.ForeColor = System.Drawing.Color.White;
            this.btndeleteProduct.Location = new System.Drawing.Point(325, 12);
            this.btndeleteProduct.Name = "btndeleteProduct";
            this.btndeleteProduct.Size = new System.Drawing.Size(112, 36);
            this.btndeleteProduct.TabIndex = 1;
            this.btndeleteProduct.Text = "Delete Product";
            this.btndeleteProduct.Click += new System.EventHandler(this.btndeleteProduct_Click);
            // 
            // btnAddProduct
            // 
            this.btnAddProduct.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAddProduct.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAddProduct.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAddProduct.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAddProduct.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAddProduct.ForeColor = System.Drawing.Color.White;
            this.btnAddProduct.Location = new System.Drawing.Point(185, 12);
            this.btnAddProduct.Name = "btnAddProduct";
            this.btnAddProduct.Size = new System.Drawing.Size(134, 36);
            this.btnAddProduct.TabIndex = 0;
            this.btnAddProduct.Text = "Add New Product";
            this.btnAddProduct.Click += new System.EventHandler(this.btnAddProduct_Click);
            // 
            // productsTableAdapter
            // 
            this.productsTableAdapter.ClearBeforeFill = true;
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
            // btnBarcodeAssigner
            // 
            this.btnBarcodeAssigner.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBarcodeAssigner.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnBarcodeAssigner.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnBarcodeAssigner.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnBarcodeAssigner.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnBarcodeAssigner.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnBarcodeAssigner.ForeColor = System.Drawing.Color.White;
            this.btnBarcodeAssigner.Location = new System.Drawing.Point(915, 12);
            this.btnBarcodeAssigner.Name = "btnBarcodeAssigner";
            this.btnBarcodeAssigner.Size = new System.Drawing.Size(104, 37);
            this.btnBarcodeAssigner.TabIndex = 6;
            this.btnBarcodeAssigner.Text = "Link Barcode";
            this.btnBarcodeAssigner.Click += new System.EventHandler(this.btnBarcodeAssigner_Click);
            // 
            // btnCategoryAssigner
            // 
            this.btnCategoryAssigner.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCategoryAssigner.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCategoryAssigner.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCategoryAssigner.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCategoryAssigner.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCategoryAssigner.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCategoryAssigner.ForeColor = System.Drawing.Color.White;
            this.btnCategoryAssigner.Location = new System.Drawing.Point(1025, 12);
            this.btnCategoryAssigner.Name = "btnCategoryAssigner";
            this.btnCategoryAssigner.Size = new System.Drawing.Size(128, 37);
            this.btnCategoryAssigner.TabIndex = 7;
            this.btnCategoryAssigner.Text = "Categorize Product";
            this.btnCategoryAssigner.Click += new System.EventHandler(this.btnCategoryAssigner_Click);
            // 
            // ProductController
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "ProductController";
            this.Size = new System.Drawing.Size(1171, 766);
            this.Load += new System.EventHandler(this.ProductController_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.guna2Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv2AdminProductTable)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.productsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.retailPOSDBDataSet2)).EndInit();
            this.guna2Panel2.ResumeLayout(false);
            this.guna2Panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2DataGridView dgv2AdminProductTable;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel2;
        private Guna.UI2.WinForms.Guna2Button btndeleteProduct;
        private Guna.UI2.WinForms.Guna2Button btnAddProduct;
        private System.Windows.Forms.Label lblSearchCount;
        private Guna.UI2.WinForms.Guna2TextBox txtSearch;
        private System.Windows.Forms.BindingSource productsBindingSource;
        private RetailPOSDBDataSet2 retailPOSDBDataSet2;
        private RetailPOSDBDataSet2TableAdapters.ProductsTableAdapter productsTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgv2ProductID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgv2ProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgv2ProductDescription;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgv2Price;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgv2StockQuantity;
        private System.Windows.Forms.DataGridViewImageColumn EditColumn;
        private System.Windows.Forms.DataGridViewImageColumn DeleteColumn;
        private System.Windows.Forms.DataGridViewImageColumn dataGridViewImageColumn1;
        private System.Windows.Forms.DataGridViewImageColumn dataGridViewImageColumn2;
        private Guna.UI2.WinForms.Guna2Button btnRefresh;
        private Guna.UI2.WinForms.Guna2Button btnBarcodeAssigner;
        private Guna.UI2.WinForms.Guna2Button btnCategoryAssigner;
    }
}
