namespace ClothingStore
{
    partial class ucProducts
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            txtSearch = new TextBox();
            cmbFilterCategory = new ComboBox();
            btnSearch = new Button();
            dgvProductsCol0 = new DataGridViewTextBoxColumn();
            dgvProductsCol1 = new DataGridViewTextBoxColumn();
            dgvProductsCol2 = new DataGridViewTextBoxColumn();
            dgvProductsCol3 = new DataGridViewTextBoxColumn();
            dgvProducts = new DataGridView();
            grpDetails = new GroupBox();
            lblName = new Label();
            txtName = new TextBox();
            lblCategory = new Label();
            cmbCategory = new ComboBox();
            lblPrice = new Label();
            txtPrice = new TextBox();
            picProduct = new PictureBox();
            btnChoosePicture = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            grpDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picProduct).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 64, 175);
            lblTitle.Location = new Point(20, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(308, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Products management";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(20, 60);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search products";
            txtSearch.Size = new Size(300, 30);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // cmbFilterCategory
            // 
            cmbFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterCategory.Items.AddRange(new object[] { "All categories", "Men", "Women", "Kids", "Accessories" });
            cmbFilterCategory.Location = new Point(330, 60);
            cmbFilterCategory.Name = "cmbFilterCategory";
            cmbFilterCategory.Size = new Size(160, 31);
            cmbFilterCategory.TabIndex = 2;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(37, 99, 235);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(500, 58);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(90, 31);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // dgvProductsCol0
            // 
            dgvProductsCol0.HeaderText = "ID";
            dgvProductsCol0.MinimumWidth = 6;
            dgvProductsCol0.Name = "dgvProductsCol0";
            dgvProductsCol0.ReadOnly = true;
            // 
            // dgvProductsCol1
            // 
            dgvProductsCol1.HeaderText = "Name";
            dgvProductsCol1.MinimumWidth = 6;
            dgvProductsCol1.Name = "dgvProductsCol1";
            dgvProductsCol1.ReadOnly = true;
            // 
            // dgvProductsCol2
            // 
            dgvProductsCol2.HeaderText = "Category";
            dgvProductsCol2.MinimumWidth = 6;
            dgvProductsCol2.Name = "dgvProductsCol2";
            dgvProductsCol2.ReadOnly = true;
            // 
            // dgvProductsCol3
            // 
            dgvProductsCol3.HeaderText = "Price";
            dgvProductsCol3.MinimumWidth = 6;
            dgvProductsCol3.Name = "dgvProductsCol3";
            dgvProductsCol3.ReadOnly = true;
            // 
            // dgvProducts
            // 
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.ColumnHeadersHeight = 29;
            dgvProducts.Columns.AddRange(new DataGridViewColumn[] { dgvProductsCol0, dgvProductsCol1, dgvProductsCol2, dgvProductsCol3 });
            dgvProducts.Location = new Point(20, 105);
            dgvProducts.MultiSelect = false;
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.RowHeadersWidth = 51;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(560, 500);
            dgvProducts.TabIndex = 4;
            // 
            // grpDetails
            // 
            grpDetails.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            grpDetails.Controls.Add(lblName);
            grpDetails.Controls.Add(txtName);
            grpDetails.Controls.Add(lblCategory);
            grpDetails.Controls.Add(cmbCategory);
            grpDetails.Controls.Add(lblPrice);
            grpDetails.Controls.Add(txtPrice);
            grpDetails.Controls.Add(picProduct);
            grpDetails.Controls.Add(btnChoosePicture);
            grpDetails.Controls.Add(btnAdd);
            grpDetails.Controls.Add(btnUpdate);
            grpDetails.Controls.Add(btnDelete);
            grpDetails.Location = new Point(600, 100);
            grpDetails.Name = "grpDetails";
            grpDetails.Size = new Size(300, 500);
            grpDetails.TabIndex = 5;
            grpDetails.TabStop = false;
            grpDetails.Text = "Product details";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(15, 30);
            lblName.Name = "lblName";
            lblName.Size = new Size(56, 23);
            lblName.TabIndex = 0;
            lblName.Text = "Name";
            // 
            // txtName
            // 
            txtName.Location = new Point(15, 52);
            txtName.Name = "txtName";
            txtName.Size = new Size(270, 30);
            txtName.TabIndex = 1;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(15, 90);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(79, 23);
            lblCategory.TabIndex = 2;
            lblCategory.Text = "Category";
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Items.AddRange(new object[] { "Men", "Women", "Kids", "Accessories" });
            cmbCategory.Location = new Point(15, 112);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(270, 31);
            cmbCategory.TabIndex = 3;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(15, 150);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(47, 23);
            lblPrice.TabIndex = 4;
            lblPrice.Text = "Price";
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(15, 172);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(270, 30);
            txtPrice.TabIndex = 5;
            // 
            // picProduct
            // 
            picProduct.BackColor = Color.FromArgb(243, 246, 250);
            picProduct.BorderStyle = BorderStyle.FixedSingle;
            picProduct.Location = new Point(15, 215);
            picProduct.Name = "picProduct";
            picProduct.Size = new Size(270, 130);
            picProduct.SizeMode = PictureBoxSizeMode.Zoom;
            picProduct.TabIndex = 6;
            picProduct.TabStop = false;
            // 
            // btnChoosePicture
            // 
            btnChoosePicture.BackColor = Color.White;
            btnChoosePicture.Cursor = Cursors.Hand;
            btnChoosePicture.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnChoosePicture.FlatStyle = FlatStyle.Flat;
            btnChoosePicture.ForeColor = Color.FromArgb(30, 64, 175);
            btnChoosePicture.Location = new Point(15, 352);
            btnChoosePicture.Name = "btnChoosePicture";
            btnChoosePicture.Size = new Size(270, 32);
            btnChoosePicture.TabIndex = 7;
            btnChoosePicture.Text = "Choose picture";
            btnChoosePicture.UseVisualStyleBackColor = false;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(37, 99, 235);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(15, 405);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(85, 36);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.White;
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.ForeColor = Color.FromArgb(30, 64, 175);
            btnUpdate.Location = new Point(107, 405);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(85, 36);
            btnUpdate.TabIndex = 9;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(220, 38, 38);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(199, 405);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(85, 36);
            btnDelete.TabIndex = 10;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // ucProducts
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            Controls.Add(lblTitle);
            Controls.Add(txtSearch);
            Controls.Add(cmbFilterCategory);
            Controls.Add(btnSearch);
            Controls.Add(dgvProducts);
            Controls.Add(grpDetails);
            Font = new Font("Segoe UI", 10F);
            Name = "ucProducts";
            Size = new Size(920, 650);
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            grpDetails.ResumeLayout(false);
            grpDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picProduct).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cmbFilterCategory;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvProductsCol0;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvProductsCol1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvProductsCol2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvProductsCol3;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.GroupBox grpDetails;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.PictureBox picProduct;
        private System.Windows.Forms.Button btnChoosePicture;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
    }
}