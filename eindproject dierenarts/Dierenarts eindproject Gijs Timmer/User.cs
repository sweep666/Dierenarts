using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace Dierenarts_eindproject_Gijs_Timmer
{
    internal class User
    {
        public int user_id;
        public string firstname;
        public string lastname;
        public string email;
        public string username;
        public string password; // hashed
        public int admin;
        public string role;
        public static User currentUser;

        public override string ToString()
        {
            return $"{firstname} {lastname} ({role})";
        }

        //public static User getCurrentUser() {
        //    return currentUser;
        //}
        

        // ---------------------------
        // GET ALL USERS
        // ---------------------------
        public static List<User> GetAll()
        {
            List<User> list = new List<User>();
            MySqlConnection con = database.start();
            con.Open();

            MySqlCommand cmd = new MySqlCommand("SELECT * FROM users", con);
            MySqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                list.Add(new User
                {
                    user_id = Convert.ToInt32(r["user_id"]),
                    firstname = Convert.ToString(r["user_firstname"]),
                    lastname = Convert.ToString(r["user_lastname"]),
                    email = Convert.ToString(r["user_email"]),
                    username = Convert.ToString(r["user_username"]),
                    password = Convert.ToString(r["user_password"]),
                    admin = Convert.ToInt32(r["user_admin"]),
                    role = Convert.ToString(r["user_role"])
                });
            }

            con.Close();
            return list;
        }

        // ---------------------------
        // ADD USER
        // ---------------------------
        public void Toevoegen()
        {
            MySqlConnection con = database.start();
            con.Open();

            string hash = BCrypt.Net.BCrypt.EnhancedHashPassword(password);

            MySqlCommand cmd = new MySqlCommand(
                @"INSERT INTO users 
                (user_firstname, user_lastname, user_email, user_username, user_password, user_admin, user_role)
                VALUES (@fn, @ln, @em, @un, @pw, @ad, @rl)", con);

            cmd.Parameters.AddWithValue("@fn", firstname);
            cmd.Parameters.AddWithValue("@ln", lastname);
            cmd.Parameters.AddWithValue("@em", email);
            cmd.Parameters.AddWithValue("@un", username);
            cmd.Parameters.AddWithValue("@pw", hash);
            cmd.Parameters.AddWithValue("@ad", admin);
            cmd.Parameters.AddWithValue("@rl", role);

            cmd.ExecuteNonQuery();
            con.Close();
        }

        // ---------------------------
        // EDIT USER
        // ---------------------------
        public void Bewerken()
        {
            MySqlConnection con = database.start();
            con.Open();

            MySqlCommand cmd = new MySqlCommand(
                @"UPDATE users SET
                    user_firstname=@fn,
                    user_lastname=@ln,
                    user_email=@em,
                    user_username=@un,
                    user_admin=@ad,
                    user_role=@rl
                WHERE user_id=@id", con);

            cmd.Parameters.AddWithValue("@fn", firstname);
            cmd.Parameters.AddWithValue("@ln", lastname);
            cmd.Parameters.AddWithValue("@em", email);
            cmd.Parameters.AddWithValue("@un", username);
            cmd.Parameters.AddWithValue("@ad", admin);
            cmd.Parameters.AddWithValue("@rl", role);
            cmd.Parameters.AddWithValue("@id", user_id);

            cmd.ExecuteNonQuery();
            con.Close();
        }

        // ---------------------------
        // DELETE USER
        // ---------------------------
        public void Verwijderen()
        {
            MySqlConnection con = database.start();
            con.Open();

            MySqlCommand cmd = new MySqlCommand(
                "DELETE FROM users WHERE user_id=@id", con);

            cmd.Parameters.AddWithValue("@id", user_id);
            cmd.ExecuteNonQuery();

            con.Close();
        }

        // ---------------------------
        // LOGIN CHECK
        // ---------------------------
        public static User GetLoginUser(string username, string password)
        {
            User u = null;

            MySqlConnection con = database.start();
            con.Open();

            MySqlCommand cmd = new MySqlCommand(
                "SELECT * FROM users WHERE user_username=@u", con);

            cmd.Parameters.AddWithValue("@u", username);

            MySqlDataReader r = cmd.ExecuteReader();

            if (r.Read())
            {
                string stored = Convert.ToString(r["user_password"]);

                bool correct = BCrypt.Net.BCrypt.EnhancedVerify(password, stored);

                if (correct)
                {
                    u = new User
                    {
                        user_id = Convert.ToInt32(r["user_id"]),
                        firstname = Convert.ToString(r["user_firstname"]),
                        lastname = Convert.ToString(r["user_lastname"]),
                        email = Convert.ToString(r["user_email"]),
                        username = Convert.ToString(r["user_username"]),
                        password = stored,
                        admin = Convert.ToInt32(r["user_admin"]),
                        role = Convert.ToString(r["user_role"])
                    };
                }
            }

            con.Close();
            return u;
        }
    }
}
