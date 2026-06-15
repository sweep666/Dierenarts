using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Dierenarts_eindproject_Gijs_Timmer
{
    public partial class FormGebruikers : Form
    {
        public FormGebruikers()
        {
            InitializeComponent();
            if (User.currentUser.admin == 0)
            {
                textBoxWachtwoord.Visible = false;
                label4.Visible = false;
            }

        }
        private void btn_toonoverzicht_Click(object sender, EventArgs e)
        {
            VerversLijst(User.GetAll());
        }

        private void VerversLijst(System.Collections.Generic.List<User> list)
        {
            lstbx_gebruikers.Items.Clear();
            foreach (User gebruiker in list)
            {
                lstbx_gebruikers.Items.Add(gebruiker);
            }
        }

        private void lstbx_gebruikers_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (lstbx_gebruikers.SelectedItem == null) return;

            User gebruikerobject = (User)lstbx_gebruikers.SelectedItem;
            txtbx_voornaam.Text = gebruikerobject.firstname;
            txtbx_achternaam.Text = gebruikerobject.lastname;
            txtbx_email.Text = gebruikerobject.email;
            txtbx_gebruikersnaam.Text = gebruikerobject.username;

        }

        private void btn_toevoeg_Click(object sender, EventArgs e)
        {
            string password = textBoxWachtwoord.Text;
            User gebruikerobject = new User
            {
                firstname = txtbx_voornaam.Text,
                lastname = txtbx_achternaam.Text,
                email = txtbx_email.Text,
                username = txtbx_gebruikersnaam.Text,
                password = BCrypt.Net.BCrypt.EnhancedHashPassword(password)
            };

            gebruikerobject.Toevoegen();

            MessageBox.Show("Gebruiker toegevoegd");

            LeegVelden();
            VerversLijst(User.GetAll());
        }

        private void btn_wijzig_Click(object sender, EventArgs e)
        {
            if (lstbx_gebruikers.SelectedItem == null)
            {
                MessageBox.Show("Selecteer eerst een gebruiker.");
                return;
            }

            User gebruikerobject = (User)lstbx_gebruikers.SelectedItem;

            gebruikerobject.firstname = txtbx_voornaam.Text;
            gebruikerobject.lastname = txtbx_achternaam.Text;
            gebruikerobject.email = txtbx_email.Text;
            gebruikerobject.username = txtbx_gebruikersnaam.Text;
            string password = textBoxWachtwoord.Text;
            gebruikerobject.password = BCrypt.Net.BCrypt.EnhancedHashPassword(password);
            gebruikerobject.Bewerken();
            MessageBox.Show("Gebruiker gewijzigd");

            LeegVelden();
            VerversLijst(User.GetAll());
        }

        private void btn_verwijder_Click(object sender, EventArgs e)
        {
            if (lstbx_gebruikers.SelectedItem == null)
            {
                MessageBox.Show("Selecteer eerst een gebruiker.");
                return;
            }

            User geselecteerd = (User)lstbx_gebruikers.SelectedItem;

            // Check: is dit de momenteel ingelogde gebruiker?
            if (User.currentUser != null && geselecteerd.user_id == User.currentUser.user_id)
            {
                MessageBox.Show("Je kunt de momenteel ingelogde gebruiker niet verwijderen.");
                return;
            }

            string naam = $"{geselecteerd.firstname} {geselecteerd.lastname}".Trim();

            var result = MessageBox.Show(
                $"Weet je zeker dat je '{naam}' wilt verwijderen?",
                "Bevestigen",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                geselecteerd.Verwijderen();
                MessageBox.Show($"{naam} is verwijderd");

                //LeegVelden();
                VerversLijst(User.GetAll());
            }
        }


        private void LeegVelden()
        {
            txtbx_voornaam.Clear();
            txtbx_achternaam.Clear();
            txtbx_email.Clear();
            txtbx_gebruikersnaam.Clear();
            lstbx_gebruikers.ClearSelected();
            textBoxWachtwoord.Clear();
        }
        private void btn_terug_Click(object sender, EventArgs e)
        {
            FormMenu f = new FormMenu();   // create the new form
            f.Show();
            this.Hide(); // show the new form
        }


        private void txtbx_gebruikersnaam_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtbx_email_TextChanged(object sender, EventArgs e)
        {

        }


        private void txtbx_achternaam_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtbx_voornaam_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
