namespace RegistrazioneMedica
{
    partial class Login
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            lblUser = new Label();
            txtUser = new TextBox();
            lblPwd = new Label();
            txtPwd = new TextBox();
            checkShwPwd = new CheckBox();
            btnEntra = new Button();
            btnAnulla = new Button();
            linklblRec = new LinkLabel();
            lblEsci = new LinkLabel();
            lblChangePwd = new LinkLabel();
            SuspendLayout();
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Location = new Point(12, 25);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(36, 15);
            lblUser.TabIndex = 0;
            lblUser.Text = "Email";
            // 
            // txtUser
            // 
            txtUser.Location = new Point(12, 43);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(170, 23);
            txtUser.TabIndex = 1;
            // 
            // lblPwd
            // 
            lblPwd.AutoSize = true;
            lblPwd.Location = new Point(12, 69);
            lblPwd.Name = "lblPwd";
            lblPwd.Size = new Size(57, 15);
            lblPwd.TabIndex = 2;
            lblPwd.Text = "Password";
            // 
            // txtPwd
            // 
            txtPwd.Location = new Point(12, 87);
            txtPwd.MaxLength = 8;
            txtPwd.Name = "txtPwd";
            txtPwd.PasswordChar = '*';
            txtPwd.Size = new Size(170, 23);
            txtPwd.TabIndex = 3;
            // 
            // checkShwPwd
            // 
            checkShwPwd.AutoSize = true;
            checkShwPwd.Location = new Point(12, 126);
            checkShwPwd.Name = "checkShwPwd";
            checkShwPwd.Size = new Size(108, 19);
            checkShwPwd.TabIndex = 4;
            checkShwPwd.Text = "Show Password";
            checkShwPwd.UseVisualStyleBackColor = true;
            checkShwPwd.CheckedChanged += checkShwPwd_CheckedChanged;
            // 
            // btnEntra
            // 
            btnEntra.Location = new Point(12, 169);
            btnEntra.Name = "btnEntra";
            btnEntra.Size = new Size(75, 23);
            btnEntra.TabIndex = 5;
            btnEntra.Text = "Entra";
            btnEntra.UseVisualStyleBackColor = true;
            btnEntra.Click += btnEntra_Click;
            // 
            // btnAnulla
            // 
            btnAnulla.Location = new Point(107, 169);
            btnAnulla.Name = "btnAnulla";
            btnAnulla.Size = new Size(75, 23);
            btnAnulla.TabIndex = 6;
            btnAnulla.Text = "Annulla";
            btnAnulla.UseVisualStyleBackColor = true;
            btnAnulla.Click += btnAnulla_Click;
            // 
            // linklblRec
            // 
            linklblRec.AutoSize = true;
            linklblRec.Location = new Point(12, 218);
            linklblRec.Name = "linklblRec";
            linklblRec.Size = new Size(77, 15);
            linklblRec.TabIndex = 7;
            linklblRec.TabStop = true;
            linklblRec.Text = "Registrazione";
            linklblRec.LinkClicked += linklblRec_LinkClicked;
            // 
            // lblEsci
            // 
            lblEsci.AutoSize = true;
            lblEsci.Location = new Point(206, 218);
            lblEsci.Name = "lblEsci";
            lblEsci.Size = new Size(27, 15);
            lblEsci.TabIndex = 8;
            lblEsci.TabStop = true;
            lblEsci.Text = "Esci";
            lblEsci.LinkClicked += lblEsci_LinkClicked;
            // 
            // lblChangePwd
            // 
            lblChangePwd.AutoSize = true;
            lblChangePwd.Location = new Point(95, 218);
            lblChangePwd.Name = "lblChangePwd";
            lblChangePwd.Size = new Size(102, 15);
            lblChangePwd.TabIndex = 9;
            lblChangePwd.TabStop = true;
            lblChangePwd.Text = "Cambio Password";
            lblChangePwd.LinkClicked += lblChangePwd_LinkClicked;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(241, 242);
            Controls.Add(lblChangePwd);
            Controls.Add(lblEsci);
            Controls.Add(linklblRec);
            Controls.Add(btnAnulla);
            Controls.Add(btnEntra);
            Controls.Add(checkShwPwd);
            Controls.Add(txtPwd);
            Controls.Add(lblPwd);
            Controls.Add(txtUser);
            Controls.Add(lblUser);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Login";
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUser;
        private Label lblPwd;
        private TextBox txtPwd;
        private CheckBox checkShwPwd;
        private Button btnEntra;
        private Button btnAnulla;
        private LinkLabel linklblRec;
        private LinkLabel lblEsci;
        private LinkLabel lblChangePwd;
        public TextBox txtUser;
    }
}
