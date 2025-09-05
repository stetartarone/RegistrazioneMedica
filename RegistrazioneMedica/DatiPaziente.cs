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
    public partial class DatiPaziente : Form
    {
        public DatiPaziente()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=DbRecMed;Integrated Security=True;Encrypt=True");
        SqlCommand cmd = new SqlCommand();

        //Inserimento paziente
        private void lblInsert_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            con.Open();
            string Inserimento = "INSERT INTO Tbl_Paziente(Nome,Cognome,Indirizzo,Telefono,Citta,Email,Data,VisitaSiNo,Note) values (@Nomi,@Cognomi,@Indirizzi,@Telefoni,@City,@IndirizzoEmail,@Date,@VisitaSiNo,@Nota)";
            cmd = new SqlCommand(Inserimento, con);
            cmd.Parameters.Add(new SqlParameter("@Nomi", SqlDbType.VarChar, 50));
            cmd.Parameters["@Nomi"].Value = txtNome.Text;
            cmd.Parameters.Add(new SqlParameter("@Cognomi", SqlDbType.VarChar, 50));
            cmd.Parameters["@Cognomi"].Value = txtCognome.Text;
            cmd.Parameters.Add(new SqlParameter("@Indirizzi", SqlDbType.VarChar, 255));
            cmd.Parameters["@Indirizzi"].Value = txtIndirizzo.Text;
            cmd.Parameters.Add(new SqlParameter("@Telefoni", SqlDbType.VarChar, 50));
            cmd.Parameters["@Telefoni"].Value = txtTelefono.Text;
            cmd.Parameters.Add(new SqlParameter("@City", SqlDbType.VarChar, 50));
            cmd.Parameters["@City"].Value = txtCitta.Text;
            cmd.Parameters.Add(new SqlParameter("@IndirizzoEmail", SqlDbType.VarChar, 50));
            cmd.Parameters["@IndirizzoEmail"].Value = txtEmail.Text;
            cmd.Parameters.Add(new SqlParameter("@Date", SqlDbType.Date));
            cmd.Parameters["@Date"].Value = txtData.Text;
            cmd.Parameters.Add(new SqlParameter("@VisitaSiNo", SqlDbType.Bit));
            cmd.Parameters["@VisitaSiNo"].Value = checkVisitaSi.Checked ? true : checkVisitaNo.Checked ? false : null;
            cmd.Parameters.Add(new SqlParameter("@Nota", SqlDbType.VarChar, 5000));
            cmd.Parameters["@Nota"].Value = txtNote.Text;
            int mail = cmd.ExecuteNonQuery();
            if (mail > 0)
            {
                MessageBox.Show("Paziente inserito correttamente ", "Paziente inserito", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Paziente già presente ", "Mail già presente", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
            }
            con.Close();
        }
        //Modifica paziente
        private void lblUpdate_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            con.Open();
            string Update = "UPDATE Tbl_Paziente set Nome = @Nome_paz,Cognome = @Cognome_paz, Indirizzo = @Indirizzi_paz, Telefono = @Telefono_paz, Citta = @Citta_paz, Email = @Email_paz, Data = @Date, VisitaSiNo = @visitasino, Note = @Nota where Email = @Email_paz";
            cmd = new SqlCommand(Update, con);
            cmd.Parameters.AddWithValue("@Nome_paz", txtNome.Text);
            cmd.Parameters.AddWithValue("@Cognome_paz", txtCognome.Text);
            cmd.Parameters.AddWithValue("@Indirizzi_paz", txtIndirizzo.Text);
            cmd.Parameters.AddWithValue("@Telefono_paz", txtTelefono.Text);
            cmd.Parameters.AddWithValue("@Citta_paz", txtCitta.Text);
            cmd.Parameters.AddWithValue("@Email_paz", txtEmail.Text);
            cmd.Parameters.AddWithValue("@Visitasino", checkVisitaSi.Checked ? true : checkVisitaNo.Checked ? false : null);
            cmd.Parameters.AddWithValue("@Date", txtData.Text);
            cmd.Parameters.AddWithValue("@Nota", txtNote.Text);
            int mail = cmd.ExecuteNonQuery();
            if (mail > 0)
            {
                MessageBox.Show("Paziente modificato correttamente ", "Paziente inserito", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Paziente non è stato modificato ", "Paziente già modificato", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
            }
            con.Close();
        }
        //Reset dei campi
        private void btnReset_Click(object sender, EventArgs e)
        {
            txtNome.Text = "";
            txtCognome.Text = "";
            txtIndirizzo.Text = "";
            txtTelefono.Text = "";
            txtCitta.Text = "";
            txtEmail.Text = "";
            txtData.Text = "";
            checkVisitaSi.Checked = false;
            checkVisitaNo.Checked = false;
            txtNote.Text = "";
            txtNome.Focus();
        }
        //Mette a Enabled tutte le caselle tranne la mail
        private void lblCanc_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            txtNome.Text = "";
            txtNome.Enabled = false;
            txtCognome.Text = "";
            txtCognome.Enabled = false;
            txtIndirizzo.Text = "";
            txtIndirizzo.Enabled = false;
            txtTelefono.Text = "";
            txtTelefono.Enabled = false;
            txtCitta.Text = "";
            txtCitta.Enabled = false;
            txtData.Text = "";
            txtData.Enabled = false;
            checkVisitaSi.Enabled = false;
            checkVisitaNo.Enabled = false;
            txtNote.Text = "";
            txtNote.Enabled = false;
        }
        //Cliccando sul pulsante Cancella "cancella il paziente" e l'utenza
        private void btnCanc_click(object sender, EventArgs e)
        {
            con.Open();
            string delete = "Delete from Tbl_Paziente where Email = @Mail;";
            //delete += "Delete from Tbl_Utenze where Users = @Utente";
            cmd = new SqlCommand(delete, con);
            cmd.Parameters.AddWithValue("@Mail", txtEmail.Text);
           // cmd.Parameters.AddWithValue("@Utente", txtEmail.Text);
            int mail = cmd.ExecuteNonQuery();
            if (mail > 0)
            {
                MessageBox.Show("Paziente cancellato con successo", "Paziente cancellato", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
              //  MessageBox.Show("Utente cancellato con successo", "Utente cancellato con successo", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                txtNome.Enabled = true;
                txtCognome.Enabled = true;
                txtIndirizzo.Enabled = true;
                txtTelefono.Enabled = true;
                txtCitta.Enabled = true;
                txtEmail.Text = "";
                txtData.Enabled = true;
                checkVisitaSi.Enabled = true;
                checkVisitaNo.Enabled = true;
                txtNote.Enabled = true;
            }
            else
            {
                MessageBox.Show("Nessu Paziente cancellato", "Paziente non presente", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
            }
            con.Close();
        }
        //Imposta l'altezza della textbox
        private void txtNote_TextChanged(object sender, EventArgs e)
        {
            txtNote.Height = 200;
        }
        //Uscita dal programma
        private void lblEsci_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Application.Exit();
        }
    }
}
