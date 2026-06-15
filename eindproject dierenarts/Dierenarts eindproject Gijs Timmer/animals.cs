using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace Dierenarts_eindproject_Gijs_Timmer
{
    internal class Animal
    {
        public int animal_id;
        public string name;
        public int customer_id;
        public string species;
        public string breed;
        public DateTime dob;
        public string gender;

        public override string ToString()
        {
            return $"{name} - {species} ({breed})";
        }

        public static List<Animal> GetAll()
        {
            List<Animal> list = new List<Animal>();
            MySqlConnection con = database.start();
            con.Open();

            MySqlCommand cmd = new MySqlCommand("SELECT * FROM animals", con);
            MySqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                list.Add(new Animal
                {
                    animal_id = Convert.ToInt32(r["animal_id"]),
                    name = Convert.ToString(r["animal_name"]),   // FIXED
                    customer_id = Convert.ToInt32(r["animal_customer_id"]),
                    species = Convert.ToString(r["animal_species"]),
                    breed = Convert.ToString(r["animal_breed"]),
                    dob = Convert.ToDateTime(r["animal_dob"]),
                    gender = Convert.ToString(r["animal_gender"])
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
                UPDATE animals SET
                animal_name=@n,
                animal_customer_id=@c,
                animal_species=@s,
                animal_breed=@b,
                animal_dob=@d,
                animal_gender=@g
                WHERE animal_id=@id", con);

            cmd.Parameters.AddWithValue("@n", name);           // FIXED
            cmd.Parameters.AddWithValue("@c", customer_id);
            cmd.Parameters.AddWithValue("@s", species);
            cmd.Parameters.AddWithValue("@b", breed);
            cmd.Parameters.AddWithValue("@d", dob);
            cmd.Parameters.AddWithValue("@g", gender);
            cmd.Parameters.AddWithValue("@id", animal_id);

            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void Verwijder()
        {
            MySqlConnection con = database.start();
            con.Open();

            MySqlCommand cmd = new MySqlCommand(
                "DELETE FROM animals WHERE animal_id=@id", con);

            cmd.Parameters.AddWithValue("@id", animal_id);
            cmd.ExecuteNonQuery();
            con.Close();
        }
        public void Toevoegen()
        {
            MySqlConnection con = database.start();
            con.Open();

            MySqlCommand cmd = new MySqlCommand(@"
        INSERT INTO animals 
        (animal_name, animal_customer_id, animal_species, animal_breed, animal_dob, animal_gender)
        VALUES
        (@n, @c, @s, @b, @d, @g);", con);

            cmd.Parameters.AddWithValue("@n", name);
            cmd.Parameters.AddWithValue("@c", customer_id);
            cmd.Parameters.AddWithValue("@s", species);
            cmd.Parameters.AddWithValue("@b", breed);
            cmd.Parameters.AddWithValue("@d", dob);
            cmd.Parameters.AddWithValue("@g", gender);

            cmd.ExecuteNonQuery();
            con.Close();
        }

    }
}
