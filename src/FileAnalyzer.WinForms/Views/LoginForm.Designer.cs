namespace FileAnalyzer.WinForms.Views
{
    partial class LoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer? components = null;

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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblUsername = new Label();
            lblPassword = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            btnLogin = new Button();
            lblRegisterInfo = new Label();
            lnkRegister = new LinkLabel();
            pnlLogin = new Panel();
            lblSignInTitle = new Label();
            pnlRegister = new Panel();
            lblConfirmPassword = new Label();
            txtConfirmPassword = new TextBox();
            lblRegisterTitle = new Label();
            lblLoginInfo = new Label();
            lnkBackToLogin = new LinkLabel();
            lblRegisterUsername = new Label();
            lblRegisterPassword = new Label();
            btnRegister = new Button();
            txtRegisterUsername = new TextBox();
            txtRegisterPassword = new TextBox();
            pnlHeader.SuspendLayout();
            pnlLogin.SuspendLayout();
            pnlRegister.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.MidnightBlue;
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(944, 85);
            pnlHeader.TabIndex = 8;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(35, 20);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(192, 40);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "File Analyzer";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblUsername.ForeColor = Color.MidnightBlue;
            lblUsername.Location = new Point(35, 85);
            lblUsername.Margin = new Padding(4, 0, 4, 0);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(73, 17);
            lblUsername.TabIndex = 9;
            lblUsername.Text = "Username:";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblPassword.ForeColor = Color.MidnightBlue;
            lblPassword.Location = new Point(35, 155);
            lblPassword.Margin = new Padding(4, 0, 4, 0);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(70, 17);
            lblPassword.TabIndex = 10;
            lblPassword.Text = "Password:";
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.White;
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtUsername.ForeColor = Color.MidnightBlue;
            txtUsername.Location = new Point(35, 108);
            txtUsername.Margin = new Padding(4);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(340, 27);
            txtUsername.TabIndex = 11;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtPassword.ForeColor = Color.MidnightBlue;
            txtPassword.Location = new Point(35, 178);
            txtPassword.Margin = new Padding(4);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(340, 27);
            txtPassword.TabIndex = 12;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.RoyalBlue;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor = Color.DodgerBlue;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(35, 235);
            btnLogin.Margin = new Padding(4);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(340, 40);
            btnLogin.TabIndex = 13;
            btnLogin.Text = "Sign In";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // lblRegisterInfo
            // 
            lblRegisterInfo.AutoSize = true;
            lblRegisterInfo.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblRegisterInfo.ForeColor = Color.DimGray;
            lblRegisterInfo.Location = new Point(65, 295);
            lblRegisterInfo.Margin = new Padding(4, 0, 4, 0);
            lblRegisterInfo.Name = "lblRegisterInfo";
            lblRegisterInfo.Size = new Size(131, 15);
            lblRegisterInfo.TabIndex = 14;
            lblRegisterInfo.Text = "Don't have an account?";
            // 
            // lnkRegister
            // 
            lnkRegister.ActiveLinkColor = Color.DodgerBlue;
            lnkRegister.AutoSize = true;
            lnkRegister.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lnkRegister.LinkColor = Color.RoyalBlue;
            lnkRegister.Location = new Point(240, 295);
            lnkRegister.Margin = new Padding(4, 0, 4, 0);
            lnkRegister.Name = "lnkRegister";
            lnkRegister.Size = new Size(93, 15);
            lnkRegister.TabIndex = 15;
            lnkRegister.TabStop = true;
            lnkRegister.Text = "Create Account";
            lnkRegister.LinkClicked += lnkRegister_LinkClicked;
            // 
            // pnlLogin
            // 
            pnlLogin.BackColor = Color.White;
            pnlLogin.BorderStyle = BorderStyle.FixedSingle;
            pnlLogin.Controls.Add(lblSignInTitle);
            pnlLogin.Controls.Add(lblRegisterInfo);
            pnlLogin.Controls.Add(lnkRegister);
            pnlLogin.Controls.Add(lblUsername);
            pnlLogin.Controls.Add(lblPassword);
            pnlLogin.Controls.Add(btnLogin);
            pnlLogin.Controls.Add(txtUsername);
            pnlLogin.Controls.Add(txtPassword);
            pnlLogin.Location = new Point(267, 145);
            pnlLogin.Name = "pnlLogin";
            pnlLogin.Size = new Size(410, 345);
            pnlLogin.TabIndex = 16;
            // 
            // lblSignInTitle
            // 
            lblSignInTitle.AutoSize = true;
            lblSignInTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSignInTitle.ForeColor = Color.MidnightBlue;
            lblSignInTitle.Location = new Point(35, 25);
            lblSignInTitle.Name = "lblSignInTitle";
            lblSignInTitle.Size = new Size(94, 32);
            lblSignInTitle.TabIndex = 16;
            lblSignInTitle.Text = "Sign In";
            // 
            // pnlRegister
            // 
            pnlRegister.Anchor = AnchorStyles.None;
            pnlRegister.BackColor = Color.White;
            pnlRegister.BorderStyle = BorderStyle.FixedSingle;
            pnlRegister.Controls.Add(lblConfirmPassword);
            pnlRegister.Controls.Add(txtConfirmPassword);
            pnlRegister.Controls.Add(lblRegisterTitle);
            pnlRegister.Controls.Add(lblLoginInfo);
            pnlRegister.Controls.Add(lnkBackToLogin);
            pnlRegister.Controls.Add(lblRegisterUsername);
            pnlRegister.Controls.Add(lblRegisterPassword);
            pnlRegister.Controls.Add(btnRegister);
            pnlRegister.Controls.Add(txtRegisterUsername);
            pnlRegister.Controls.Add(txtRegisterPassword);
            pnlRegister.Location = new Point(267, 145);
            pnlRegister.Name = "pnlRegister";
            pnlRegister.Size = new Size(410, 410);
            pnlRegister.TabIndex = 17;
            pnlRegister.Visible = false;
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.BackColor = Color.Transparent;
            lblConfirmPassword.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblConfirmPassword.ForeColor = Color.MidnightBlue;
            lblConfirmPassword.Location = new Point(35, 225);
            lblConfirmPassword.Margin = new Padding(4, 0, 4, 0);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(124, 17);
            lblConfirmPassword.TabIndex = 25;
            lblConfirmPassword.Text = "Confirm Password:";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.BackColor = Color.White;
            txtConfirmPassword.BorderStyle = BorderStyle.FixedSingle;
            txtConfirmPassword.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtConfirmPassword.ForeColor = Color.MidnightBlue;
            txtConfirmPassword.Location = new Point(35, 248);
            txtConfirmPassword.Margin = new Padding(4);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(340, 27);
            txtConfirmPassword.TabIndex = 26;
            txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // lblRegisterTitle
            // 
            lblRegisterTitle.AutoSize = true;
            lblRegisterTitle.BackColor = Color.Transparent;
            lblRegisterTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblRegisterTitle.ForeColor = Color.MidnightBlue;
            lblRegisterTitle.Location = new Point(35, 25);
            lblRegisterTitle.Name = "lblRegisterTitle";
            lblRegisterTitle.Size = new Size(189, 32);
            lblRegisterTitle.TabIndex = 24;
            lblRegisterTitle.Text = "Create Account";
            // 
            // lblLoginInfo
            // 
            lblLoginInfo.AutoSize = true;
            lblLoginInfo.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblLoginInfo.ForeColor = Color.DimGray;
            lblLoginInfo.Location = new Point(55, 365);
            lblLoginInfo.Margin = new Padding(4, 0, 4, 0);
            lblLoginInfo.Name = "lblLoginInfo";
            lblLoginInfo.Size = new Size(142, 15);
            lblLoginInfo.TabIndex = 22;
            lblLoginInfo.Text = "Already have an account?";
            // 
            // lnkBackToLogin
            // 
            lnkBackToLogin.ActiveLinkColor = Color.DodgerBlue;
            lnkBackToLogin.AutoSize = true;
            lnkBackToLogin.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lnkBackToLogin.LinkColor = Color.RoyalBlue;
            lnkBackToLogin.Location = new Point(235, 365);
            lnkBackToLogin.Margin = new Padding(4, 0, 4, 0);
            lnkBackToLogin.Name = "lnkBackToLogin";
            lnkBackToLogin.Size = new Size(90, 15);
            lnkBackToLogin.TabIndex = 23;
            lnkBackToLogin.TabStop = true;
            lnkBackToLogin.Text = "Back to Sign In";
            lnkBackToLogin.LinkClicked += lnkBackToLogin_LinkClicked;
            // 
            // lblRegisterUsername
            // 
            lblRegisterUsername.AutoSize = true;
            lblRegisterUsername.BackColor = Color.Transparent;
            lblRegisterUsername.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblRegisterUsername.ForeColor = Color.MidnightBlue;
            lblRegisterUsername.Location = new Point(35, 85);
            lblRegisterUsername.Margin = new Padding(4, 0, 4, 0);
            lblRegisterUsername.Name = "lblRegisterUsername";
            lblRegisterUsername.Size = new Size(73, 17);
            lblRegisterUsername.TabIndex = 17;
            lblRegisterUsername.Text = "Username:";
            // 
            // lblRegisterPassword
            // 
            lblRegisterPassword.AutoSize = true;
            lblRegisterPassword.BackColor = Color.Transparent;
            lblRegisterPassword.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblRegisterPassword.ForeColor = Color.MidnightBlue;
            lblRegisterPassword.Location = new Point(35, 155);
            lblRegisterPassword.Margin = new Padding(4, 0, 4, 0);
            lblRegisterPassword.Name = "lblRegisterPassword";
            lblRegisterPassword.Size = new Size(70, 17);
            lblRegisterPassword.TabIndex = 18;
            lblRegisterPassword.Text = "Password:";
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.RoyalBlue;
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatAppearance.MouseOverBackColor = Color.DodgerBlue;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(34, 300);
            btnRegister.Margin = new Padding(4);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(340, 40);
            btnRegister.TabIndex = 21;
            btnRegister.Text = "Create Account";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // txtRegisterUsername
            // 
            txtRegisterUsername.BackColor = Color.White;
            txtRegisterUsername.BorderStyle = BorderStyle.FixedSingle;
            txtRegisterUsername.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtRegisterUsername.ForeColor = Color.MidnightBlue;
            txtRegisterUsername.Location = new Point(35, 108);
            txtRegisterUsername.Margin = new Padding(4);
            txtRegisterUsername.Name = "txtRegisterUsername";
            txtRegisterUsername.Size = new Size(340, 27);
            txtRegisterUsername.TabIndex = 19;
            // 
            // txtRegisterPassword
            // 
            txtRegisterPassword.BackColor = Color.White;
            txtRegisterPassword.BorderStyle = BorderStyle.FixedSingle;
            txtRegisterPassword.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtRegisterPassword.ForeColor = Color.MidnightBlue;
            txtRegisterPassword.Location = new Point(35, 178);
            txtRegisterPassword.Margin = new Padding(4);
            txtRegisterPassword.Name = "txtRegisterPassword";
            txtRegisterPassword.Size = new Size(340, 27);
            txtRegisterPassword.TabIndex = 20;
            txtRegisterPassword.UseSystemPasswordChar = true;
            // 
            // LoginForm
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(944, 561);
            Controls.Add(pnlRegister);
            Controls.Add(pnlLogin);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "File Analyzer - Login";
            Load += LoginForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlLogin.ResumeLayout(false);
            pnlLogin.PerformLayout();
            pnlRegister.ResumeLayout(false);
            pnlRegister.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblRegisterInfo;
        private System.Windows.Forms.LinkLabel lnkRegister;
        private System.Windows.Forms.Panel pnlLogin;
        private System.Windows.Forms.Label lblSignInTitle;
        private System.Windows.Forms.Panel pnlRegister;
        private System.Windows.Forms.Label lblRegisterTitle;
        private System.Windows.Forms.Label lblLoginInfo;
        private System.Windows.Forms.LinkLabel lnkBackToLogin;
        private System.Windows.Forms.Label lblRegisterUsername;
        private System.Windows.Forms.Label lblRegisterPassword;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.TextBox txtRegisterUsername;
        private System.Windows.Forms.TextBox txtRegisterPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.TextBox txtConfirmPassword;
    }
}