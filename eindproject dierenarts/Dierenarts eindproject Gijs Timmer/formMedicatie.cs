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
    public partial class formMedicatie : Form
    {
        public formMedicatie()
        {
            InitializeComponent();
        }
        private void VerversLijst(List<Medication> list)
        {
            lstbx_medicatie.Items.Clear();
            foreach (Medication medicatieobj in list)
            {
                lstbx_medicatie.Items.Add(medicatieobj);
            }
        }

        private void btn_toonoverzicht_Click(object sender, EventArgs e)
        {
            VerversLijst(Medication.GetAll());
        }

        private void btn_zoeken_Click(object sender, EventArgs e)
        {
            string zoekNaamMedicatie = txtbx_zoeken.Text.Trim();
            VerversLijst(Medication.findName(zoekNaamMedicatie));
        }

        private void btn_terug_Click(object sender, EventArgs e)
        {
            FormMenu f = new FormMenu();   // create the new form
            f.Show();
            this.Hide(); // show the new form
        }



        private void lstbx_medicatie_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstbx_medicatie.SelectedItem == null) return;

            Medication medicatieobject = ((Medication)lstbx_medicatie.SelectedItem);
            txtbx_naam.Text = medicatieobject.name;
            txtbx_beschrijving.Text = medicatieobject.description;
            txtbx_prijs.Text = medicatieobject.price.ToString("0.00");
        }
        private void LeegVelden()
        {
            txtbx_naam.Clear();
            txtbx_beschrijving.Clear();
            txtbx_prijs.Clear();
            txtbx_zoeken.Clear();
            lstbx_medicatie.ClearSelected();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtbx_zoeken_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void txtbx_prijs_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtbx_beschrijving_TextChanged(object sender, EventArgs e)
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

        private void btn_toevoeg_Click_1(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtbx_prijs.Text, out decimal prijs))
            {
                MessageBox.Show("Voer een geldige prijs in.");
                return;
            }

            Medication medicatieobject = new Medication
            {
                name = txtbx_naam.Text,
                description = txtbx_beschrijving.Text,
                price = prijs
            };

            medicatieobject.add();

            MessageBox.Show("Medicatie toegevoegd");

            LeegVelden();
            VerversLijst(Medication.GetAll());
        }

        private void btn_wijzig_Click_1(object sender, EventArgs e)
        {
            if (lstbx_medicatie.SelectedItem == null)
            {
                MessageBox.Show("Selecteer eerst een medicatie.");
                return;
            }

            if (!decimal.TryParse(txtbx_prijs.Text, out decimal prijs))
            {
                MessageBox.Show("Voer een geldige prijs in.");
                return;
            }

            Medication medicatieobject = (Medication)lstbx_medicatie.SelectedItem;
            medicatieobject.name = txtbx_naam.Text;
            medicatieobject.description = txtbx_beschrijving.Text;
            medicatieobject.price = prijs;

            medicatieobject.Wijzigen();
            MessageBox.Show("Medicatie gewijzigd");

            LeegVelden();
            VerversLijst(Medication.GetAll());
        }

        private void btn_verwijder_Click_1(object sender, EventArgs e)
        {
            if (lstbx_medicatie.SelectedItem == null)
            {
                MessageBox.Show("Selecteer eerst een medicatie.");
                return;
            }

            Medication medicatieobject = (Medication)lstbx_medicatie.SelectedItem;
            string naam = medicatieobject.name;

            var result = MessageBox.Show(
                $"Weet je zeker dat je '{naam}' wilt verwijderen?",
                "Bevestigen",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                medicatieobject.Verwijder();
                MessageBox.Show($"{naam} is verwijderd");

                LeegVelden();
                VerversLijst(Medication.GetAll());
            }
        }
    }
}
