using Mysqlx.Crud;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Management.Instrumentation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Dierenarts_eindproject_Gijs_Timmer
{
    public partial class FormMenu : Form
    {
        public static FormMenu instance;
        public Label labl1;
        


        public FormMenu()
        {
            InitializeComponent();
        
            instance = this;
         
            // Koppel de designer label aan jouw variabele
            labl1 = label1;
          
            this.Size = new Size(800, 400);
            FormMenu.instance.labl1.Text = "Welkom " + User.currentUser.firstname + " " + User.currentUser.lastname + "!";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void FormMenu_Load(object sender, EventArgs e)
        {


        }

        private void button6_Click(object sender, EventArgs e)
        {
            Dashboard f = new Dashboard();   // create the new form
            f.Show();
            this.Hide(); // show the new form
        }

        private void button8_Click(object sender, EventArgs e)
        {
            // Sluit het menu
            this.Hide();

            // Open opnieuw het login-scherm
            FormLogin login = new FormLogin();
            login.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            formMedicatie f = new formMedicatie();   // create the new form
            f.Show();
            this.Hide(); // show the new form
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Dokter f = new Dokter();   // create the new form
            f.Show();
            this.Hide(); // show the new form
        }

        private void button3_Click(object sender, EventArgs e)
        {
            formbehandelingen f = new formbehandelingen();   // create the new form
            f.Show();
            this.Hide(); // show the new form
        }

        private void button4_Click(object sender, EventArgs e)
        {
            FormKlanten f = new FormKlanten();   // create the new form
            f.Show();
            this.Hide(); // show the new form
        }

        private void button5_Click(object sender, EventArgs e)
        {
            FormDieren f = new FormDieren();   // create the new form
            f.Show();
            this.Hide(); // show the new form
        }

        private void button7_Click(object sender, EventArgs e)
        {
            FormGebruikers f = new FormGebruikers();   // create the new form
            f.Show();
            this.Hide(); // show the new form
        }
    }
}
