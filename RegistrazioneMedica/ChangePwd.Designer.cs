namespace RegistrazioneMedica
{
    partial class ChangePwd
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ChangePwd));
            lblNewPwd = new Label();
            txtNewPwd = new TextBox();
            lblConfPwd = new Label();
            txtConfPwd = new TextBox();
            btnUpdPwd = new Button();
            checkShowPwd = new CheckBox();
            btnAnnulla = new Button();
            lblLogin = new LinkLabel();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblOldPwd = new Label();
            txtOldPwd = new TextBox();
            SuspendLayout();
            // 
            // lblNewPwd
            // 
            lblNewPwd.AutoSize = true;
            lblNewPwd.Location = new Point(14, 118);
            lblNewPwd.Name = "lblNewPwd";
            lblNewPwd.Size = new Size(84, 15);
            lblNewPwd.TabIndex = 2;
            lblNewPwd.Text = "New Password";
            // 
            // txtNewPwd
            // 
            txtNewPwd.Location = new Point(14, 136);
            txtNewPwd.MaxLength = 8;
            txtNewPwd.Name = "txtNewPwd";
            txtNewPwd.PasswordChar = '*';
            txtNewPwd.Size = new Size(153, 23);
            txtNewPwd.TabIndex = 3;
            // 
            // lblConfPwd
            // 
            lblConfPwd.AutoSize = true;
            lblConfPwd.Location = new Point(14, 162);
            lblConfPwd.Name = "lblConfPwd";
            lblConfPwd.Size = new Size(113, 15);
            lblConfPwd.TabIndex = 4;
            lblConfPwd.Text = "Conferma Password";
            // 
            // txtConfPwd
            // 
            txtConfPwd.Location = new Point(14, 180);
            txtConfPwd.MaxLength = 8;
            txtConfPwd.Name = "txtConfPwd";
            txtConfPwd.PasswordChar = '*';
            txtConfPwd.Size = new Size(153, 23);
            txtConfPwd.TabIndex = 5;
            // 
            // btnUpdPwd
            // 
            btnUpdPwd.Location = new Point(14, 249);
            btnUpdPwd.Name = "btnUpdPwd";
            btnUpdPwd.Size = new Size(75, 23);
            btnUpdPwd.TabIndex = 6;
            btnUpdPwd.Text = "Modifica";
            btnUpdPwd.UseVisualStyleBackColor = true;
            btnUpdPwd.Click += btnUpdPwd_Click;
            // 
            // checkShowPwd
            // 
            checkShowPwd.AutoSize = true;
            checkShowPwd.Location = new Point(14, 209);
            checkShowPwd.Name = "checkShowPwd";
            checkShowPwd.Size = new Size(108, 19);
            checkShowPwd.TabIndex = 7;
            checkShowPwd.Text = "Show Password";
            checkShowPwd.UseVisualStyleBackColor = true;
            checkShowPwd.CheckedChanged += checkShowPwd_CheckedChanged;
            // 
            // btnAnnulla
            // 
            btnAnnulla.Location = new Point(107, 249);
            btnAnnulla.Name = "btnAnnulla";
            btnAnnulla.Size = new Size(75, 23);
            btnAnnulla.TabIndex = 8;
            btnAnnulla.Text = "Annulla";
            btnAnnulla.UseVisualStyleBackColor = true;
            btnAnnulla.Click += btnAnnulla_Click;
            // 
            // lblLogin
            // 
            lblLogin.AutoSize = true;
            lblLogin.Location = new Point(14, 293);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new Size(37, 15);
            lblLogin.TabIndex = 9;
            lblLogin.TabStop = true;
            lblLogin.Text = "Login";
            lblLogin.LinkClicked += lblLogin_LinkClicked;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(14, 21);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(36, 15);
            lblEmail.TabIndex = 10;
            lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(14, 39);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(153, 23);
            txtEmail.TabIndex = 11;
            // 
            // lblOldPwd
            // 
            lblOldPwd.AutoSize = true;
            lblOldPwd.Location = new Point(14, 74);
            lblOldPwd.Name = "lblOldPwd";
            lblOldPwd.Size = new Size(79, 15);
            lblOldPwd.TabIndex = 12;
            lblOldPwd.Text = "Old Password";
            // 
            // txtOldPwd
            // 
            txtOldPwd.Location = new Point(14, 92);
            txtOldPwd.Name = "txtOldPwd";
            txtOldPwd.Size = new Size(153, 23);
            txtOldPwd.TabIndex = 13;
            // 
            // ChangePwd
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(242, 325);
            Controls.Add(txtOldPwd);
            Controls.Add(lblOldPwd);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(lblLogin);
            Controls.Add(btnAnnulla);
            Controls.Add(checkShowPwd);
            Controls.Add(btnUpdPwd);
            Controls.Add(txtConfPwd);
            Controls.Add(lblConfPwd);
            Controls.Add(txtNewPwd);
            Controls.Add(lblNewPwd);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "ChangePwd";
            Text = "ChangePwd";
            Load += ChangePwd_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblNewPwd;
        private TextBox txtNewPwd;
        private Label lblConfPwd;
        private TextBox txtConfPwd;
        private Button btnUpdPwd;
        private CheckBox checkShowPwd;
        private Button btnAnnulla;
        private LinkLabel lblLogin;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblOldPwd;
        private TextBox txtOldPwd;
    }
}