using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace Dierenarts_eindproject_Gijs_Timmer
{
    internal class Medication
    {
        public int medication_id;
        public string name;
        public string description;
        public decimal price;

        public override string ToString()
        {
            return $"{name} (€{price:F2})";
        }

        public static List<Medication> GetAll()
        {
            List<Medication> list = new List<Medication>();
            MySqlConnection con = database.start();
            con.Open();

            MySqlCommand cmd = new MySqlCommand("SELECT * FROM medications", con);
            MySqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                list.Add(new Medication
                {
                    medication_id = Convert.ToInt32(r["medication_id"]),
                    name = Convert.ToString(r["medication_name"]),
                    description = Convert.ToString(r["medication_description"]),
                    price = Convert.ToDecimal(r["medication_price"])
                });
            }

            con.Close();
            return list;
        }

        public void Wijzigen()
        {
            MySqlConnection con = database.start();
            con.Open();

            MySqlCommand cmd = new MySqlCommand(@"
                UPDATE medications SET
                medication_name=@n,
                medication_description=@d,
                medication_price=@p
                WHERE medication_id=@id", con);

            cmd.Parameters.AddWithValue("@n", name);
            cmd.Parameters.AddWithValue("@d", description);
            cmd.Parameters.AddWithValue("@p", price);
            cmd.Parameters.AddWithValue("@id", medication_id);

            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void Verwijder()
        {
            MySqlConnection con = database.start();
            con.Open();
            MySqlCommand cmd = new MySqlCommand(
                "DELETE FROM medications WHERE medication_id=@id", con);
            cmd.Parameters.AddWithValue("@id", medication_id);
            cmd.ExecuteNonQuery();
            con.Close();
        }
        public static List<Medication> findName(string Naam)
        {
            List<Medication> medicatielist = new List<Medication>();
            MySqlConnection con = database.start();
            con.Open();

            MySqlCommand myCommand = new MySqlCommand();
            myCommand.Connection = con;
            myCommand.CommandText = @"SELECT * FROM medications WHERE medication_name LIKE @zoekNaam";
            myCommand.Parameters.AddWithValue("@zoekNaam", "%" + Naam + "%");
            MySqlDataReader reader = myCommand.ExecuteReader();

            while (reader.Read())
            {
                Medication medicatieobject = new Medication();
                medicatieobject.name = Convert.ToString(reader["medication_name"]);
                medicatieobject.description = Convert.ToString(reader["medication_description"]);
                medicatieobject.price = Convert.ToDecimal(reader["medication_price"]);
                medicatielist.Add(medicatieobject);
            }
            con.Close();
            return medicatielist;
        }
        public void add()
        {
            MySqlConnection con = database.start();
            con.Open();
            MySqlCommand myCommand = new MySqlCommand();
            myCommand.Connection = con;
            myCommand.CommandText = @"
                INSERT INTO medications 
                (medication_name, medication_description, medication_price) 
                VALUES 
                (@naam, @beschrijving, @prijs);
            ";

            myCommand.Parameters.AddWithValue("@naam", this.name);
            myCommand.Parameters.AddWithValue("@beschrijving", this.description);
            myCommand.Parameters.AddWithValue("@prijs", this.price);

            myCommand.ExecuteNonQuery();
            myCommand.Dispose();
            con.Close();
        }
    }
}
