using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Dierenarts_eindproject_Gijs_Timmer
{
    public partial class FormKlanten : Form
    {
        public FormKlanten()
        {
            InitializeComponent();
        }

        private void btn_terug_Click(object sender, EventArgs e)
        {
            FormMenu f = new FormMenu();
            f.Show();
            this.Hide();
        }

        private void btn_toonoverzicht_Click(object sender, EventArgs e)
        {
            lstbx_klanten.Items.Clear();

            List<Customer> klanten = Customer.GetAll();
            foreach (Customer klant in klanten)
            {
                lstbx_klanten.Items.Add(klant);
            }
        }

        private void lstbx_klanten_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstbx_klanten.SelectedItem == null) return;

            Customer klant = (Customer)lstbx_klanten.SelectedItem;

            txtbx_voornaam.Text = klant.firstname;
            txtbx_achternaam.Text = klant.lastname;
            txtbx_adres.Text = klant.address;
            txtbx_postcode.Text = klant.zipcode;
            txtbx_stad.Text = klant.city;
            txtbx_email.Text = klant.email;
            txtbx_telefoon.Text = klant.phone;
        }

        private void btn_toevoeg_Click(object sender, EventArgs e)
        {
            Customer klant = new Customer
            {
                firstname = txtbx_voornaam.Text,
                lastname = txtbx_achternaam.Text,
                address = txtbx_adres.Text,
                zipcode = txtbx_postcode.Text,
                city = txtbx_stad.Text,
                email = txtbx_email.Text,
                phone = txtbx_telefoon.Text
            };

            klant.Toevoegen();
            MessageBox.Show("Klant toegevoegd");

            ClearFields();
            btn_toonoverzicht_Click(sender, e);
        }

        private void btn_wijzig_Click(object sender, EventArgs e)
        {
            if (lstbx_klanten.SelectedItem == null)
            {
                MessageBox.Show("Selecteer eerst een klant.");
                return;
            }

            Customer klant = (Customer)lstbx_klanten.SelectedItem;

            klant.firstname = txtbx_voornaam.Text;
            klant.lastname = txtbx_achternaam.Text;
            klant.address = txtbx_adres.Text;
            klant.zipcode = txtbx_postcode.Text;
            klant.city = txtbx_stad.Text;
            klant.email = txtbx_email.Text;
            klant.phone = txtbx_telefoon.Text;

            klant.Wijzigen();
            MessageBox.Show("Klant gewijzigd");

            ClearFields();
            btn_toonoverzicht_Click(sender, e);
        }

        private void btn_verwijder_Click(object sender, EventArgs e)
        {
            if (lstbx_klanten.SelectedItem == null)
            {
                MessageBox.Show("Selecteer een klant om te verwijderen.");
                return;
            }

            Customer klant = (Customer)lstbx_klanten.SelectedItem;

            if (MessageBox.Show($"Weet je zeker dat je {klant.firstname} {klant.lastname} wilt verwijderen?",
                "Bevestigen", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                klant.Verwijder();
                MessageBox.Show("Klant verwijderd");

                ClearFields();
                btn_toonoverzicht_Click(sender, e);
            }
        }

        private void ClearFields()
        {
            txtbx_voornaam.Clear();
            txtbx_achternaam.Clear();
            txtbx_adres.Clear();
            txtbx_postcode.Clear();
            txtbx_stad.Clear();
            txtbx_email.Clear();
            txtbx_telefoon.Clear();
            lstbx_klanten.ClearSelected();
        }
        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void txtbx_email_TextChanged(object sender, EventArgs e) { }
        private void label8_Click(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void txtbx_stad_TextChanged(object sender, EventArgs e) { }
        private void txtbx_postcode_TextChanged(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void txtbx_achternaam_TextChanged(object sender, EventArgs e) { }
        private void txtbx_telefoon_TextChanged(object sender, EventArgs e) { }
        private void txtbx_adres_TextChanged(object sender, EventArgs e) { }
        private void txtbx_voornaam_TextChanged(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
    }
}

