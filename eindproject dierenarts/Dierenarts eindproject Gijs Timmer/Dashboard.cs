using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Dierenarts_eindproject_Gijs_Timmer
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
            LoadDashboard();

        }

        private void LoadDashboard()
        {

            try
            {
                using (MySqlConnection con = database.start())
                {
                    con.Open();

                    LoadTotals();

                    VulHerkomst(con);

                    VulBehandelingenPerBehandelaar(con);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fout bij het laden van het dashboard: " + ex.Message);
            }

        }

        private void LoadTotals()
        {
            using (MySqlConnection con = database.start())
            {
                con.Open();

                textBoxKlantCount.Text = GetCount(con, "customers").ToString();
                textBoxDierCount.Text = GetCount(con, "animals").ToString();
                textBoxBehandelCount.Text = GetCount(con, "treatments").ToString();
                textBoxDokterCount.Text = GetCount(con, "practitioners").ToString();
            }
        }

        private int GetCount(MySqlConnection con, string table)
        {
            MySqlCommand cmd = new MySqlCommand($"SELECT COUNT(*) FROM {table};", con);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
        private void VulHerkomst(MySqlConnection con)
        {
            lstbx_herkomst.Items.Clear();

            string sql = @"
                SELECT customer_city, COUNT(*) AS aantal
                FROM customers
                GROUP BY customer_city
                ORDER BY aantal DESC, customer_city;
            ";

            using (MySqlCommand cmd = new MySqlCommand(sql, con))
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    string stad = Convert.ToString(reader["customer_city"]);
                    int aantal = Convert.ToInt32(reader["aantal"]);

                    if (string.IsNullOrWhiteSpace(stad))
                        stad = "(onbekend)";

                    lstbx_herkomst.Items.Add($"{stad}: {aantal} klant(en)");
                }
            }
        }

        private void VulBehandelingenPerBehandelaar(MySqlConnection con)
        {
            lstbx_behandelingen.Items.Clear();

            string sqlPractitioners = @"
                SELECT practitioner_id, practitioner_firstname, practitioner_lastname
                FROM practitioners;
            ";

            using (MySqlCommand cmdPrac = new MySqlCommand(sqlPractitioners, con))
            using (MySqlDataReader reader = cmdPrac.ExecuteReader())
            {
                List<int> ids = new List<int>();
                List<string> namen = new List<string>();

                while (reader.Read())
                {
                    int id = Convert.ToInt32(reader["practitioner_id"]);
                    string voornaam = Convert.ToString(reader["practitioner_firstname"]);
                    string achternaam = Convert.ToString(reader["practitioner_lastname"]);
                    string naam = $"{voornaam} {achternaam}".Trim();

                    ids.Add(id);
                    namen.Add(naam);
                }

                reader.Close();

                for (int i = 0; i < ids.Count; i++)
                {
                    int practitionerId = ids[i];
                    string naam = namen[i];

                    string sqlCount = @"
                        SELECT COUNT(*)
                        FROM treatments
                        WHERE treatment_practitioner_id = @id;
                    ";

                    using (MySqlCommand cmdCount = new MySqlCommand(sqlCount, con))
                    {
                        cmdCount.Parameters.AddWithValue("@id", practitionerId);
                        object result = cmdCount.ExecuteScalar();
                        int aantalBehandelingen = Convert.ToInt32(result);

                        lstbx_behandelingen.Items.Add($"{naam}: {aantalBehandelingen} behandeling(en)");
                    }
                }
            }
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBoxDokterCount_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxBehandelCount_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxDierCount_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxKlantCount_TextChanged(object sender, EventArgs e)
        {

        }

        private void chart2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void buttonTerug_Click(object sender, EventArgs e)
        {
            FormMenu f = new FormMenu();   // create the new form
            f.Show();
            this.Hide(); // show the new form
        }
    }
}
