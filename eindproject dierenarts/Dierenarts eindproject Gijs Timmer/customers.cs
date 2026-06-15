using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace Dierenarts_eindproject_Gijs_Timmer
{
    internal class Customer
    {
        public int customer_id;
        public string firstname;
        public string lastname;
        public string address;
        public string zipcode;
        public string city;
        public string email;
        public string phone;

        public override string ToString()
        {
            return $"{firstname} {lastname}";
        }

        public static List<Customer> GetAll()
        {
            List<Customer> list = new List<Customer>();
            MySqlConnection con = database.start();
            con.Open();

            MySqlCommand cmd = new MySqlCommand("SELECT * FROM customers", con);
            MySqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                list.Add(new Customer
                {
                    customer_id = Convert.ToInt32(r["customer_id"]),
                    firstname = Convert.ToString(r["customer_firstname"]),
                    lastname = Convert.ToString(r["customer_lastname"]),
                    address = Convert.ToString(r["customer_address"]),
                    zipcode = Convert.ToString(r["customer_zipcode"]),
                    city = Convert.ToString(r["customer_city"]),
                    email = Convert.ToString(r["customer_email"]),
                    phone = Convert.ToString(r["customer_phone"])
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
                INSERT INTO customers 
                (customer_firstname, customer_lastname, customer_address, customer_zipcode, customer_city, customer_email, customer_phone)
                VALUES (@f, @l, @a, @z, @c, @e, @p)", con);

            cmd.Parameters.AddWithValue("@f", firstname);
            cmd.Parameters.AddWithValue("@l", lastname);
            cmd.Parameters.AddWithValue("@a", address);
            cmd.Parameters.AddWithValue("@z", zipcode);
            cmd.Parameters.AddWithValue("@c", city);
            cmd.Parameters.AddWithValue("@e", email);
            cmd.Parameters.AddWithValue("@p", phone);

            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void Wijzigen()
        {
            MySqlConnection con = database.start();
            con.Open();

            MySqlCommand cmd = new MySqlCommand(@"
                UPDATE customers SET
                    customer_firstname=@f,
                    customer_lastname=@l,
                    customer_address=@a,
                    customer_zipcode=@z,
                    customer_city=@c,
                    customer_email=@e,
                    customer_phone=@p
                WHERE customer_id=@id", con);

            cmd.Parameters.AddWithValue("@f", firstname);
            cmd.Parameters.AddWithValue("@l", lastname);
            cmd.Parameters.AddWithValue("@a", address);
            cmd.Parameters.AddWithValue("@z", zipcode);
            cmd.Parameters.AddWithValue("@c", city);
            cmd.Parameters.AddWithValue("@e", email);
            cmd.Parameters.AddWithValue("@p", phone);
            cmd.Parameters.AddWithValue("@id", customer_id);

            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void Verwijder()
        {
            MySqlConnection con = database.start();
            con.Open();

            MySqlCommand cmd = new MySqlCommand(
                "DELETE FROM customers WHERE customer_id=@id", con);

            cmd.Parameters.AddWithValue("@id", customer_id);

            cmd.ExecuteNonQuery();
            con.Close();
        }
    }
}
