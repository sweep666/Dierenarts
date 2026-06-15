using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace Dierenarts_eindproject_Gijs_Timmer
{
    internal class Practitioner
    {
        public int practitioner_id;
        public string firstname;
        public string middlename;
        public string lastname;
        public string specialism;
        public string email;

        public override string ToString()
        {
            return $"{firstname} {middlename} {lastname}".Replace("  ", " ").Trim();
        }

        public static List<Practitioner> GetAll()
        {
            List<Practitioner> list = new List<Practitioner>();
            MySqlConnection con = database.start();
            con.Open();

            MySqlCommand cmd = new MySqlCommand("SELECT * FROM practitioners", con);
            MySqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                list.Add(new Practitioner
                {
                    practitioner_id = Convert.ToInt32(r["practitioner_id"]),
                    firstname = Convert.ToString(r["practitioner_firstname"]),
                    middlename = Convert.ToString(r["practitioner_middlename"]),
                    lastname = Convert.ToString(r["practitioner_lastname"]),
                    specialism = Convert.ToString(r["practitioner_specialism"]),
                    email = Convert.ToString(r["practitioner_email"])
                });
            }

            con.Close();
            return list;
        }

        public void Toevoegen()
        {
            MySqlConnection con = database.start();
            con.Open();

            MySqlCommand cmd = new MySqlCommand(@"
                INSERT INTO practitioners
                (practitioner_firstname, practitioner_middlename, practitioner_lastname, practitioner_specialism, practitioner_email)
                VALUES (@f, @m, @l, @s, @e)", con);

            cmd.Parameters.AddWithValue("@f", firstname);
            cmd.Parameters.AddWithValue("@m", middlename);
            cmd.Parameters.AddWithValue("@l", lastname);
            cmd.Parameters.AddWithValue("@s", specialism);
            cmd.Parameters.AddWithValue("@e", email);

            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void Wijzigen()
        {
            MySqlConnection con = database.start();
            con.Open();

            MySqlCommand cmd = new MySqlCommand(@"
                UPDATE practitioners SET
                practitioner_firstname=@f,
                practitioner_middlename=@m,
                practitioner_lastname=@l,
                practitioner_specialism=@s,
                practitioner_email=@e
                WHERE practitioner_id=@id", con);

            cmd.Parameters.AddWithValue("@f", firstname);
            cmd.Parameters.AddWithValue("@m", middlename);
            cmd.Parameters.AddWithValue("@l", lastname);
            cmd.Parameters.AddWithValue("@s", specialism);
            cmd.Parameters.AddWithValue("@e", email);
            cmd.Parameters.AddWithValue("@id", practitioner_id);

            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void Verwijder()
        {
            MySqlConnection con = database.start();
            con.Open();

            MySqlCommand cmd = new MySqlCommand(
                "DELETE FROM practitioners WHERE practitioner_id=@id", con);

            cmd.Parameters.AddWithValue("@id", practitioner_id);
            cmd.ExecuteNonQuery();
            con.Close();
        }
    }
}
