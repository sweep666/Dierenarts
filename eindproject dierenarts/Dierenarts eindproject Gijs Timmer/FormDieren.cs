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
    public partial class FormDieren : Form
    {
        public FormDieren()
        {
            InitializeComponent();
        }

        private void btn_terug_Click(object sender, EventArgs e)
        {
            FormMenu f = new FormMenu();   // create the new form
            f.Show();
            this.Hide(); // show the new form
        }
        private void btn_toonoverzicht_Click(object sender, EventArgs e)
        {
            lstbx_dieren.Items.Clear();

            List<Animal> dieren = Animal.GetAll();
            foreach (Animal dier in dieren)
            {
                lstbx_dieren.Items.Add(dier);
            }
        }

        private void lstbx_dieren_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstbx_dieren.SelectedItem == null) return;

            Animal dier = (Animal)lstbx_dieren.SelectedItem;

            txtbx_naam.Text = dier.name;
            txtbx_klantid.Text = dier.customer_id.ToString();
            txtbx_soort.Text = dier.species;
            txtbx_ras.Text = dier.breed;
            txtbx_gender.Text = dier.gender;
            txtbx_geboortedatum.Text = dier.dob != DateTime.MinValue
                ? dier.dob.ToString("dd-MM-yyyy")
                : "";
        }

        private void btn_toevoeg_Click(object sender, EventArgs e)
        {
            Animal dier = new Animal();
            dier.name = txtbx_naam.Text;

            if (!int.TryParse(txtbx_klantid.Text, out int klantId))
            {
                MessageBox.Show("KlantId moet een getal zijn.");
                return;
            }
            dier.customer_id = klantId;

            dier.species = txtbx_soort.Text;
            dier.breed = txtbx_ras.Text;
            dier.gender = txtbx_gender.Text;

            if (!DateTime.TryParse(txtbx_geboortedatum.Text, out DateTime geboortedatum))
            {
                MessageBox.Show("Ongeldige geboortedatum. Gebruik bijv. 31-01-2025.");
                return;
            }
            dier.dob = geboortedatum;

            dier.Toevoegen();

            MessageBox.Show("Dier toegevoegd");

            LeegVelden();
            btn_toonoverzicht_Click(sender, e);
        }

        private void btn_wijzig_Click(object sender, EventArgs e)
        {
            if (lstbx_dieren.SelectedItem == null)
            {
                MessageBox.Show("Selecteer eerst een dier.");
                return;
            }

            Animal dier = (Animal)lstbx_dieren.SelectedItem;

            dier.name = txtbx_naam.Text;

            if (!int.TryParse(txtbx_klantid.Text, out int klantId))
            {
                MessageBox.Show("KlantId moet een getal zijn.");
                return;
            }
            dier.customer_id = klantId;

            dier.species = txtbx_soort.Text;
            dier.breed = txtbx_ras.Text;
            dier.gender = txtbx_gender.Text;

            if (!DateTime.TryParse(txtbx_geboortedatum.Text, out DateTime geboortedatum))
            {
                MessageBox.Show("Ongeldige geboortedatum. Gebruik bijv. 31-01-2025.");
                return;
            }
            dier.dob = geboortedatum;

            dier.Wijzigen();

            MessageBox.Show("Dier gewijzigd");

            LeegVelden();
            btn_toonoverzicht_Click(sender, e);
        }

        private void btn_verwijder_Click(object sender, EventArgs e)
        {
            if (lstbx_dieren.SelectedItem == null)
            {
                MessageBox.Show("Selecteer eerst een dier.");
                return;
            }

            Animal dier = (Animal)lstbx_dieren.SelectedItem;

            var result = MessageBox.Show(
                $"Weet je zeker dat je {dier.name} wilt verwijderen?",
                "Bevestigen",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                dier.Verwijder();
                MessageBox.Show("Dier verwijderd");

                LeegVelden();
                btn_toonoverzicht_Click(sender, e);
            }
        }

        private void LeegVelden()
        {
            txtbx_naam.Clear();
            txtbx_klantid.Clear();
            txtbx_soort.Clear();
            txtbx_ras.Clear();
            txtbx_geboortedatum.Clear();
            txtbx_gender.Clear();
            lstbx_dieren.ClearSelected();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }






        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void txtbx_gender_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtbx_geboortedatum_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }



        private void txtbx_klantid_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtbx_ras_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtbx_soort_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtbx_naam_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
