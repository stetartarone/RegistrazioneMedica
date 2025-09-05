using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RegistrazioneMedica
{
    public partial class ChangePwd : Form
    {
        public ChangePwd(TextBox txtUser)
        {
            InitializeComponent();
            txtEmail.Text = txtUser.Text;
        }
        private void ChangePwd_Load(object sender, EventArgs e)
        {

        }
        //Connessione al database
        SqlConnection con = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=DbRecMed;Integrated Security=True;Encrypt=True");
        //Modifica Password
        private void btnUpdPwd_Click(object sender, EventArgs e)
        {
            if(txtConfPwd.Text != txtNewPwd.Text)
            {
                MessageBox.Show("Le password non coincidono", "Password non coindono", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            }
            else
            {
                string Updatepwd = "UPDATE Tbl_Utenze set Password = @nuovapwd, NewPassword = @nuovapwd,ConfPassword = @confermapwd where Users = @indirizzomail";
                SqlCommand cmd = new SqlCommand(Updatepwd, con);
                cmd.Parameters.AddWithValue("@vecchiapwd", txtOldPwd.Text);
                cmd.Parameters.AddWithValue("@nuovapwd", txtNewPwd.Text);
                cmd.Parameters.AddWithValue("@confermapwd", txtConfPwd.Text);
                cmd.Parameters.AddWithValue("@indirizzomail", txtEmail.Text);
                con.Open();
                int modificapwd = cmd.ExecuteNonQuery();
                if (modificapwd > 0)
                {
                    MessageBox.Show("La password è stata modificata", "Password Modificata", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

                }
                else
                {
                    MessageBox.Show("La password non è stata modificata", "Password non Modificata", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                }
                con.Close();
            }
        }
        //Annulla
        private void btnAnnulla_Click(object sender, EventArgs e)
        {
            txtEmail.Text = "";
            txtOldPwd.Text = "";
            txtNewPwd.Text = "";
            txtConfPwd.Text = "";
        }
        //Visualizza Password
        private void checkShowPwd_CheckedChanged(object sender, EventArgs e)
        {
            if (checkShowPwd.Checked)
            {
                txtOldPwd.PasswordChar = '\0';
                txtNewPwd.PasswordChar = '\0';
                txtConfPwd.PasswordChar = '\0';
            }
            else
            {
                txtNewPwd.PasswordChar = '*';
                txtConfPwd.PasswordChar = '*';
            }
        }
        //Torna alla schermata di Login
        private void lblLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new Login().Show();
            this.Hide();
        }
    }
}
