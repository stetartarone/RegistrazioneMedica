using Microsoft.Data.SqlClient;

namespace RegistrazioneMedica
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }
        //Connessione al database
        SqlConnection con = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=DbRecMed;Integrated Security=True;Encrypt=True");
        SqlCommand cmd = new SqlCommand();
        private void btnEntra_Click(object sender, EventArgs e)
        {
            con.Open();
            string cmdSelect = "Select * from Tbl_Utenze where Users = @Id AND Password = @password";
            cmd = new SqlCommand(cmdSelect, con);
            cmd.Parameters.AddWithValue("@Id", txtUser.Text);
            cmd.Parameters.AddWithValue("@password", txtPwd.Text);
            SqlDataReader dr = cmd.ExecuteReader();
            dr.Read();
            if (dr.HasRows == true)
            {
                this.Hide();
                new DatiPaziente().Show();
            }
            else
            {
                MessageBox.Show("Mail non registrata", "Login Fallito", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUser.Text = "";
                txtPwd.Text = "";
                txtUser.Focus();
            }
            dr.Close();
            con.Close();
        }
        //Annulla
        private void btnAnulla_Click(object sender, EventArgs e)
        {
            txtUser.Text = "";
            txtPwd.Text = "";
            txtUser.Focus();
        }
        //Visualizza la pwssword
        private void checkShwPwd_CheckedChanged(object sender, EventArgs e)
        {
            if (checkShwPwd.Checked)
            {
                txtPwd.PasswordChar = '\0';
            }
            else
            {
                txtPwd.PasswordChar = '*';
            }
        }
        //Esci dal programma
        private void lblEsci_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Application.Exit();
        }
        //Vai alla  pagina Registrazione
        private void linklblRec_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new Registrazione().Show();
            this.Hide();
        }
        //Va alla schermata di Cambio Password
        private void lblChangePwd_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            new ChangePwd(txtUser).Show();
        }
    }
}
