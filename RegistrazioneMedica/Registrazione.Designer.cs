namespace RegistrazioneMedica
{
    partial class Registrazione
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Registrazione));
            label1 = new Label();
            txtMail = new TextBox();
            btnRec = new Button();
            lblLogin = new LinkLabel();
            btnAnulla = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 20);
            label1.Name = "label1";
            label1.Size = new Size(36, 15);
            label1.TabIndex = 0;
            label1.Text = "Email";
            // 
            // txtMail
            // 
            txtMail.Location = new Point(12, 38);
            txtMail.Name = "txtMail";
            txtMail.Size = new Size(154, 23);
            txtMail.TabIndex = 1;
            // 
            // btnRec
            // 
            btnRec.Location = new Point(12, 76);
            btnRec.Name = "btnRec";
            btnRec.Size = new Size(90, 23);
            btnRec.TabIndex = 4;
            btnRec.Text = "Registrazione";
            btnRec.UseVisualStyleBackColor = true;
            btnRec.Click += btnRec_Click;
            // 
            // lblLogin
            // 
            lblLogin.AutoSize = true;
            lblLogin.Location = new Point(12, 113);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new Size(37, 15);
            lblLogin.TabIndex = 5;
            lblLogin.TabStop = true;
            lblLogin.Text = "Login";
            lblLogin.LinkClicked += lblLogin_LinkClicked;
            // 
            // btnAnulla
            // 
            btnAnulla.Location = new Point(124, 76);
            btnAnulla.Name = "btnAnulla";
            btnAnulla.Size = new Size(75, 23);
            btnAnulla.TabIndex = 6;
            btnAnulla.Text = "Annulla";
            btnAnulla.UseVisualStyleBackColor = true;
            btnAnulla.Click += btnAnulla_Click;
            // 
            // Registrazione
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(251, 139);
            Controls.Add(btnAnulla);
            Controls.Add(lblLogin);
            Controls.Add(btnRec);
            Controls.Add(txtMail);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Registrazione";
            Text = "Registrazione";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtMail;
        private Button btnRec;
        private LinkLabel lblLogin;
        private Button btnAnulla;
    }
}