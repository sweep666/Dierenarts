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
    public partial class Dokter : Form
    {
        public Dokter()
        {
            InitializeComponent();
        }

        private void btn_toevoeg_Click(object sender, EventArgs e)
        {
            Practitioner dokterobject = new Practitioner
            {
                firstname = txtbx_voornaam.Text,
                middlename = txtbx_tussenvoegsel.Text,
                lastname = txtbx_achternaam.Text,
                specialism = txtbx_specialisme.Text,
                email = txtbx_email.Text
            };

            dokterobject.Toevoegen();

            MessageBox.Show("Dokter toegevoegd");
            LeegVelden();
            VerversLijst(Practitioner.GetAll());

        }

        private void btn_wijzig_Click(object sender, EventArgs e)
        {
            if (lstbx_dokters.SelectedItem == null)
            {
                MessageBox.Show("Selecteer eerst een dokter.");
                return;
            }

            Practitioner dokterobject = (Practitioner)lstbx_dokters.SelectedItem;

            dokterobject.firstname = txtbx_voornaam.Text;
            dokterobject.middlename = txtbx_tussenvoegsel.Text;
            dokterobject.lastname = txtbx_achternaam.Text;
            dokterobject.specialism = txtbx_specialisme.Text;
            dokterobject.email = txtbx_email.Text;

            dokterobject.Wijzigen();

            MessageBox.Show("Dokter gewijzigd");

            LeegVelden();
            VerversLijst(Practitioner.GetAll());
        }

        private void btn_verwijder_Click(object sender, EventArgs e)
        {
            if (lstbx_dokters.SelectedItem == null)
            {
                MessageBox.Show("Selecteer eerst een dokter.");
                return;
            }

            Practitioner dokterobject = (Practitioner)lstbx_dokters.SelectedItem;

            string naam = dokterobject.ToString();

            if (MessageBox.Show($"Weet je zeker dat je '{naam}' wilt verwijderen?",
                "Bevestigen", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                dokterobject.Verwijder();

                MessageBox.Show($"{naam} is verwijderd");

                LeegVelden();
                VerversLijst(Practitioner.GetAll());
            }
        }

        private void btn_terug_Click(object sender, EventArgs e)
        {
            FormMenu f = new FormMenu();   // create the new form
            f.Show();
            this.Hide(); // show the new form
        }

        private void btn_toonoverzicht_Click(object sender, EventArgs e)
        {
            VerversLijst(Practitioner.GetAll());
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void lstbx_dokters_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstbx_dokters.SelectedItem == null) return;

            Practitioner dokterobject = (Practitioner)lstbx_dokters.SelectedItem;

            txtbx_voornaam.Text = dokterobject.firstname;
            txtbx_tussenvoegsel.Text = dokterobject.middlename;
            txtbx_achternaam.Text = dokterobject.lastname;
            txtbx_specialisme.Text = dokterobject.specialism;
            txtbx_email.Text = dokterobject.email;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void LeegVelden()
        {
            txtbx_voornaam.Clear();
            txtbx_tussenvoegsel.Clear();
            txtbx_achternaam.Clear();
            txtbx_specialisme.Clear();
            txtbx_email.Clear();
            lstbx_dokters.ClearSelected();
        }
        private void VerversLijst(List<Practitioner> list)
        {
            lstbx_dokters.Items.Clear();
            foreach (Practitioner dokterobj in list)
            {
                lstbx_dokters.Items.Add(dokterobj);
            }
        }

    }
}
