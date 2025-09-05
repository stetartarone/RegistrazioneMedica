using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Mail;
using System.Net;
using System.Windows.Forms;
using System.Data.Common;

namespace RegistrazioneMedica
{
    public partial class Registrazione : Form
    {
        public Registrazione()
        {
            InitializeComponent();
        }
        //Registra
        private void btnRec_Click(object sender, EventArgs e)
        {
            string genera = GenerateRandomString(8);
            SqlConnection con = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=DbRecMed;Integrated Security=True;Encrypt=True");
            con.Open();
            string verifica = "Select * from Tbl_Utenze where Users = @Utente";
            SqlCommand cmdVerifica = new SqlCommand(verifica, con);
            cmdVerifica.Parameters.AddWithValue("@Utente", txtMail.Text);
            SqlDataReader dr = cmdVerifica.ExecuteReader();
            dr.Read();
           if (dr.HasRows == true)
            {
                MessageBox.Show("L'utenza e già presente ", "Mail Presente", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
            }
            else
            {
                string insert = "INSERT INTO Tbl_Utenze (Users,Password) values(@Utenza,@Pwd)";
                SqlCommand cmd = new SqlCommand(insert, con);
                cmd.Parameters.AddWithValue("@Utenza", txtMail.Text);
                cmd.Parameters.AddWithValue("@Pwd", genera);
                dr.Close();
                try
                {
                    int righerestituite = cmd.ExecuteNonQuery();
                    if (righerestituite == 1)
                    {
                        //Manda mail
                        MailMessage m = new MailMessage(new MailAddress("aministrazionemedica@libero.it", "Amministrazione Medica"), new MailAddress(txtMail.Text));
                        m.Subject = "Conferma Registrazione";
                        m.Body = "Buongiono, grazie per esserti registrato la tua mail è: " + txtMail.Text + " e la tua password è:" + genera + " Ricordati prima di accedere di cambiare la password cliccando sul link Cambia Password nella form. Grazie e cordiali saluti.";
                        m.From = new MailAddress("aministrazionemedica@libero.it");
                        m.Bcc.Add("aministrazionemedica@libero.it");
                        m.IsBodyHtml = true;
                        SmtpClient smtp = new SmtpClient("smtp.libero.it");
                        smtp.Credentials = new NetworkCredential("aministrazionemedica@libero.it", "Adminmed1010!");
                        smtp.EnableSsl = true;
                        smtp.Send(m);
                        MessageBox.Show("Mail di registrazione inviata", "Mail inviata con successo", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    string messaggio;
                    messaggio = ex.Message;
                    MessageBox.Show(messaggio);
                }
                finally
                {
                    con.Close();
                }
            }
        }
        //Genera password casuale
        static string GenerateRandomString(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            StringBuilder stringBuilder = new StringBuilder();
            Random random = new Random();

            for (int i = 0; i < length; i++)
            {
                int index = random.Next(chars.Length);
                stringBuilder.Append(chars[index]);
            }

            return stringBuilder.ToString();
        }
        //Ritorna alla schermata di Login
        private void lblLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new Login().Show();
            this.Hide();
        }
        //Mette a blank le text Email 
        private void btnAnulla_Click(object sender, EventArgs e)
        {
            txtMail.Text = "";
            txtMail.Focus();
        }
    }
}
