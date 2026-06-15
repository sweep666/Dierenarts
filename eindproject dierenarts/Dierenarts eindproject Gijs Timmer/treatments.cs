using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace Dierenarts_eindproject_Gijs_Timmer
{
    internal class Treatment
    {
        public int Id;
        public DateTime Date;
        public TimeSpan Time;
        public int CustomerId;
        public int PractitionerId;

        public override string ToString()
        {
            return $"{Date:dd-MM-yyyy} {Time}";
        }

        // Wordt gebruikt door jouw Form
        public static List<Treatment> GetBehandelingen()
        {
            return GetAll();
        }

        public static List<Treatment> GetAll()
        {
            List<Treatment> list = new List<Treatment>();
            MySqlConnection con = database.start();
            con.Open();

            MySqlCommand cmd = new MySqlCommand("SELECT * FROM treatments", con);
            MySqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                list.Add(new Treatment
                {
                    Id = Convert.ToInt32(r["treatment_id"]),
                    Date = Convert.ToDateTime(r["treatment_date"]),
                    Time = TimeSpan.Parse(r["treatment_time"].ToString()),
                    CustomerId = Convert.ToInt32(r["treatment_customer_id"]),
                    PractitionerId = Convert.ToInt32(r["treatment_practitioner_id"])
                });
            }

            con.Close();
            return list;
        }

        // Wordt gebruikt door jouw Form (GetOpmerkingenVoorBehandeling)
        public static List<string> GetOpmerkingenVoorBehandeling(int treatmentId)
        {
            List<string> opmerkingen = new List<string>();

            MySqlConnection con = database.start();
            con.Open();

            MySqlCommand cmd = new MySqlCommand(
                "SELECT treatmentlines_comments FROM treatmentlines WHERE treatmentlines_treatment_id=@id",
                con
            );

            cmd.Parameters.AddWithValue("@id", treatmentId);

            MySqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                string comment = Convert.ToString(r["treatmentlines_comments"]);
                if (!string.IsNullOrWhiteSpace(comment))
                    opmerkingen.Add(comment);
            }

            con.Close();
            return opmerkingen;
        }
    }
}
