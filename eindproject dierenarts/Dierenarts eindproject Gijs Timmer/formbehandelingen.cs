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
    public partial class formbehandelingen : Form
    {
        public formbehandelingen()
        {
            InitializeComponent();
        }

        private void lstbx_behandelingen_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstbx_behandelingen.SelectedItem == null)
                return;

            Treatment behandeling = (Treatment)lstbx_behandelingen.SelectedItem;

            lstbx_opmerkingen.Items.Clear();
            List<string> opmerkingen = Treatment.GetOpmerkingenVoorBehandeling(behandeling.Id);

            if (opmerkingen.Count == 0)
            {
                lstbx_opmerkingen.Items.Add("Geen opmerkingen voor deze behandeling.");
                return;
            }

            foreach (string opm in opmerkingen)
            {
                lstbx_opmerkingen.Items.Add(opm);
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
            lstbx_behandelingen.Items.Clear();

            List<Treatment> behandelingen = Treatment.GetBehandelingen();
            foreach (Treatment b in behandelingen)
            {
                lstbx_behandelingen.Items.Add(b);
            }

            lstbx_opmerkingen.Items.Clear();
        }

        private void lstbx_opmerkingen_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
