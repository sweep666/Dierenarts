using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace Dierenarts_eindproject_Gijs_Timmer
{
    internal class TreatmentLine
    {
        public int id;
        public int treatment_id;
        public int medication_id;
        public int animal_id;
        public string comments;
        public int quantity;

        public static List<TreatmentLine> GetAllFromTreatment(int treatmentId)
        {
            List<TreatmentLine> list = new List<TreatmentLine>();
            MySqlConnection con = database.start();
            con.Open();

            MySqlCommand cmd = new MySqlCommand(
                "SELECT * FROM treatmentlines WHERE treatmentlines_treatment_id=@id", con);

            cmd.Parameters.AddWithValue("@id", treatmentId);
            MySqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                list.Add(new TreatmentLine
                {
                    id = Convert.ToInt32(r["treatmentlines_id"]),
                    treatment_id = Convert.ToInt32(r["treatmentlines_treatment_id"]),
                    medication_id = Convert.ToInt32(r["treatmentlines_medication_id"]),
                    animal_id = Convert.ToInt32(r["treatmentlines_animal_id"]),
                    comments = Convert.ToString(r["treatmentlines_comments"]),
                    quantity = Convert.ToInt32(r["treatmentlines_quantity"])
                });
            }

            con.Close();
            return list;
        }
    }
}
