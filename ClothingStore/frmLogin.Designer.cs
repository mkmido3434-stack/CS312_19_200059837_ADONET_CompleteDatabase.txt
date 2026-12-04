namespace ClothingStore
{
    partial class frmLogin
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
            pnlTop = new Panel();
            lblBrand = new Label();
            lblSub = new Label();
            lblUser = new Label();
            txtUsername = new TextBox();
            lblPass = new Label();
            txtPassword = new TextBox();
            chkRemember = new CheckBox();
            btnLogin = new Button();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(37, 99, 235);
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(420, 10);
            pnlTop.TabIndex = 0;
            // 
            // lblBrand
            // 
            lblBrand.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblBrand.ForeColor = Color.FromArgb(30, 64, 175);
            lblBrand.Location = new Point(0, 70);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(420, 50);
            lblBrand.TabIndex = 1;
            lblBrand.Text = "Urban Wear";
            lblBrand.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSub
            // 
            lblSub.ForeColor = Color.FromArgb(107, 114, 128);
            lblSub.Location = new Point(0, 120);
            lblSub.Name = "lblSub";
            lblSub.Size = new Size(420, 26);
            lblSub.TabIndex = 2;
            lblSub.Text = "Store manager";
            lblSub.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Location = new Point(60, 185);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(87, 23);
            lblUser.TabIndex = 3;
            lblUser.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(60, 210);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "admin";
            txtUsername.Size = new Size(300, 30);
            txtUsername.TabIndex = 4;
            // 
            // lblPass
            // 
            lblPass.AutoSize = true;
            lblPass.Location = new Point(60, 255);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(80, 23);
            lblPass.TabIndex = 5;
            lblPass.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(60, 280);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "password";
            txtPassword.Size = new Size(300, 30);
            txtPassword.TabIndex = 6;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // chkRemember
            // 
            chkRemember.AutoSize = true;
            chkRemember.Location = new Point(60, 325);
            chkRemember.Name = "chkRemember";
            chkRemember.Size = new Size(144, 27);
            chkRemember.TabIndex = 7;
            chkRemember.Text = "Remember me";
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(37, 99, 235);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(60, 370);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(300, 44);
            btnLogin.TabIndex = 8;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click_1;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(420, 500);
            Controls.Add(pnlTop);
            Controls.Add(lblBrand);
            Controls.Add(lblSub);
            Controls.Add(lblUser);
            Controls.Add(txtUsername);
            Controls.Add(lblPass);
            Controls.Add(txtPassword);
            Controls.Add(chkRemember);
            Controls.Add(btnLogin);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login - Urban Wear";
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.CheckBox chkRemember;
        private System.Windows.Forms.Button btnLogin;
    }
}