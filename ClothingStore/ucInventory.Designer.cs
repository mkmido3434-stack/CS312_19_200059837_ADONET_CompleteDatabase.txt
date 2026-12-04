namespace ClothingStore
{
    partial class ucInventory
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
            txtInvSearch = new TextBox();
            cmbSize = new ComboBox();
            cmbColor = new ComboBox();
            btnFilter = new Button();
            dgvInventoryCol0 = new DataGridViewTextBoxColumn();
            dgvInventoryCol1 = new DataGridViewTextBoxColumn();
            dgvInventoryCol2 = new DataGridViewTextBoxColumn();
            dgvInventoryCol3 = new DataGridViewTextBoxColumn();
            dgvInventoryCol4 = new DataGridViewTextBoxColumn();
            dgvInventory = new DataGridView();
            grpStock = new GroupBox();
            lblSelected = new Label();
            txtItem = new TextBox();
            lblQty = new Label();
            numQty = new NumericUpDown();
            btnAddStock = new Button();
            btnRemoveStock = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvInventory).BeginInit();
            grpStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numQty).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 64, 175);
            lblTitle.Location = new Point(20, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(320, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Inventory management";
            // 
            // txtInvSearch
            // 
            txtInvSearch.Location = new Point(20, 60);
            txtInvSearch.Name = "txtInvSearch";
            txtInvSearch.PlaceholderText = "Search item";
            txtInvSearch.Size = new Size(300, 30);
            txtInvSearch.TabIndex = 1;
            // 
            // cmbSize
            // 
            cmbSize.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSize.Items.AddRange(new object[] { "All sizes", "S", "M", "L", "XL" });
            cmbSize.Location = new Point(330, 60);
            cmbSize.Name = "cmbSize";
            cmbSize.Size = new Size(120, 31);
            cmbSize.TabIndex = 2;
            // 
            // cmbColor
            // 
            cmbColor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbColor.Items.AddRange(new object[] { "All colors", "Black", "White", "Blue", "Red" });
            cmbColor.Location = new Point(460, 60);
            cmbColor.Name = "cmbColor";
            cmbColor.Size = new Size(140, 31);
            cmbColor.TabIndex = 3;
            // 
            // btnFilter
            // 
            btnFilter.BackColor = Color.FromArgb(37, 99, 235);
            btnFilter.Cursor = Cursors.Hand;
            btnFilter.FlatAppearance.BorderSize = 0;
            btnFilter.FlatStyle = FlatStyle.Flat;
            btnFilter.ForeColor = Color.White;
            btnFilter.Location = new Point(610, 58);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(90, 31);
            btnFilter.TabIndex = 4;
            btnFilter.Text = "Filter";
            btnFilter.UseVisualStyleBackColor = false;
            // 
            // dgvInventoryCol0
            // 
            dgvInventoryCol0.HeaderText = "Product";
            dgvInventoryCol0.MinimumWidth = 6;
            dgvInventoryCol0.Name = "dgvInventoryCol0";
            dgvInventoryCol0.ReadOnly = true;
            // 
            // dgvInventoryCol1
            // 
            dgvInventoryCol1.HeaderText = "Size";
            dgvInventoryCol1.MinimumWidth = 6;
            dgvInventoryCol1.Name = "dgvInventoryCol1";
            dgvInventoryCol1.ReadOnly = true;
            // 
            // dgvInventoryCol2
            // 
            dgvInventoryCol2.HeaderText = "Color";
            dgvInventoryCol2.MinimumWidth = 6;
            dgvInventoryCol2.Name = "dgvInventoryCol2";
            dgvInventoryCol2.ReadOnly = true;
            // 
            // dgvInventoryCol3
            // 
            dgvInventoryCol3.HeaderText = "Quantity";
            dgvInventoryCol3.MinimumWidth = 6;
            dgvInventoryCol3.Name = "dgvInventoryCol3";
            dgvInventoryCol3.ReadOnly = true;
            // 
            // dgvInventoryCol4
            // 
            dgvInventoryCol4.HeaderText = "Status";
            dgvInventoryCol4.MinimumWidth = 6;
            dgvInventoryCol4.Name = "dgvInventoryCol4";
            dgvInventoryCol4.ReadOnly = true;
            // 
            // dgvInventory
            // 
            dgvInventory.AllowUserToAddRows = false;
            dgvInventory.AllowUserToDeleteRows = false;
            dgvInventory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dgvInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInventory.BackgroundColor = Color.White;
            dgvInventory.ColumnHeadersHeight = 29;
            dgvInventory.Columns.AddRange(new DataGridViewColumn[] { dgvInventoryCol0, dgvInventoryCol1, dgvInventoryCol2, dgvInventoryCol3, dgvInventoryCol4 });
            dgvInventory.Location = new Point(20, 105);
            dgvInventory.MultiSelect = false;
            dgvInventory.Name = "dgvInventory";
            dgvInventory.ReadOnly = true;
            dgvInventory.RowHeadersVisible = false;
            dgvInventory.RowHeadersWidth = 51;
            dgvInventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInventory.Size = new Size(620, 500);
            dgvInventory.TabIndex = 5;
            // 
            // grpStock
            // 
            grpStock.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            grpStock.Controls.Add(lblSelected);
            grpStock.Controls.Add(txtItem);
            grpStock.Controls.Add(lblQty);
            grpStock.Controls.Add(numQty);
            grpStock.Controls.Add(btnAddStock);
            grpStock.Controls.Add(btnRemoveStock);
            grpStock.Location = new Point(660, 100);
            grpStock.Name = "grpStock";
            grpStock.Size = new Size(240, 270);
            grpStock.TabIndex = 6;
            grpStock.TabStop = false;
            grpStock.Text = "Adjust stock";
            // 
            // lblSelected
            // 
            lblSelected.AutoSize = true;
            lblSelected.Location = new Point(15, 30);
            lblSelected.Name = "lblSelected";
            lblSelected.Size = new Size(113, 23);
            lblSelected.TabIndex = 0;
            lblSelected.Text = "Selected item";
            // 
            // txtItem
            // 
            txtItem.BackColor = Color.FromArgb(243, 246, 250);
            txtItem.Location = new Point(15, 52);
            txtItem.Name = "txtItem";
            txtItem.ReadOnly = true;
            txtItem.Size = new Size(210, 30);
            txtItem.TabIndex = 1;
            // 
            // lblQty
            // 
            lblQty.AutoSize = true;
            lblQty.Location = new Point(15, 92);
            lblQty.Name = "lblQty";
            lblQty.Size = new Size(76, 23);
            lblQty.TabIndex = 2;
            lblQty.Text = "Quantity";
            // 
            // numQty
            // 
            numQty.Location = new Point(15, 114);
            numQty.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQty.Name = "numQty";
            numQty.Size = new Size(210, 30);
            numQty.TabIndex = 3;
            numQty.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // btnAddStock
            // 
            btnAddStock.BackColor = Color.FromArgb(37, 99, 235);
            btnAddStock.Cursor = Cursors.Hand;
            btnAddStock.FlatAppearance.BorderSize = 0;
            btnAddStock.FlatStyle = FlatStyle.Flat;
            btnAddStock.ForeColor = Color.White;
            btnAddStock.Location = new Point(15, 165);
            btnAddStock.Name = "btnAddStock";
            btnAddStock.Size = new Size(210, 38);
            btnAddStock.TabIndex = 4;
            btnAddStock.Text = "Add stock";
            btnAddStock.UseVisualStyleBackColor = false;
            btnAddStock.Click += btnAddStock_Click;
            // 
            // btnRemoveStock
            // 
            btnRemoveStock.BackColor = Color.White;
            btnRemoveStock.Cursor = Cursors.Hand;
            btnRemoveStock.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnRemoveStock.FlatStyle = FlatStyle.Flat;
            btnRemoveStock.ForeColor = Color.FromArgb(30, 64, 175);
            btnRemoveStock.Location = new Point(15, 212);
            btnRemoveStock.Name = "btnRemoveStock";
            btnRemoveStock.Size = new Size(210, 38);
            btnRemoveStock.TabIndex = 5;
            btnRemoveStock.Text = "Remove stock";
            btnRemoveStock.UseVisualStyleBackColor = false;
            // 
            // ucInventory
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            Controls.Add(lblTitle);
            Controls.Add(txtInvSearch);
            Controls.Add(cmbSize);
            Controls.Add(cmbColor);
            Controls.Add(btnFilter);
            Controls.Add(dgvInventory);
            Controls.Add(grpStock);
            Font = new Font("Segoe UI", 10F);
            Name = "ucInventory";
            Size = new Size(920, 650);
            ((System.ComponentModel.ISupportInitialize)dgvInventory).EndInit();
            grpStock.ResumeLayout(false);
            grpStock.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numQty).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtInvSearch;
        private System.Windows.Forms.ComboBox cmbSize;
        private System.Windows.Forms.ComboBox cmbColor;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvInventoryCol0;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvInventoryCol1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvInventoryCol2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvInventoryCol3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvInventoryCol4;
        private System.Windows.Forms.DataGridView dgvInventory;
        private System.Windows.Forms.GroupBox grpStock;
        private System.Windows.Forms.Label lblSelected;
        private System.Windows.Forms.TextBox txtItem;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.NumericUpDown numQty;
        private System.Windows.Forms.Button btnAddStock;
        private System.Windows.Forms.Button btnRemoveStock;
    }
}