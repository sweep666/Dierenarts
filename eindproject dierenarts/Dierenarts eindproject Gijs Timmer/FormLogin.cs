using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Dierenarts_eindproject_Gijs_Timmer
{
    public partial class FormLogin : Form
    {
      
        public FormLogin()
        {
            InitializeComponent();

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }


        private void button1_Click(object sender, EventArgs e)
        {
            string gebruikersnaam = textBoxGebruikersnaam.Text;
            string wachtwoord = textBoxWachtwoord.Text;


            string wachtwoordHash = BCrypt.Net.BCrypt.EnhancedHashPassword(wachtwoord);

            User gebruikersobject = User.GetLoginUser(gebruikersnaam, wachtwoord);
            if (gebruikersobject != null)
            {
                string voornaam = gebruikersobject.firstname;
                string achternaam = gebruikersobject.lastname;
                User.currentUser = gebruikersobject;
                FormMenu formLogin = new FormMenu();
                formLogin.Show();
                this.Hide();

            }
            else
            {
                MessageBox.Show("ongeldige login");
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
