using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Users
{
    internal class Program
    {

        public static string ConnectionString = "server=localhost;database=users;user=root;password=";
        public static MySqlConnection Conn = new MySqlConnection(ConnectionString);
        public static void InsertData(string name, string email, string password)
        {
            Conn.Open();

            string sql = "INSERT INTO data (name, email, password) VALUES (@name, @email, @password)";

            MySqlCommand cmd = new MySqlCommand(sql, Conn);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@password", password);

            cmd.ExecuteNonQuery();

            Conn.Close();
        }
        public static void ReadData()
        {
            Conn.Open();

            string sql = "SELECT * FROM data";

            MySqlCommand cmd = new MySqlCommand(sql, Conn);

            Conn.Close();

            MySqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Console.WriteLine($"{dr.GetInt32(0)} {dr.GetString(1)} {dr.GetString(2)} {dr.GetString(3)} {dr.GetDateTime(4)}");
            }
        }

        public static void DeleteUser(int id)
        {
            Conn.Open();

            string sql = "DELETE FROM data WHERE Id = ";

            MySqlCommand cmd = new MySqlCommand(sql, Conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();

            Conn.Close();
        }

        public static void UpdateUser(int id, string name, string email, string password)
        {
            Conn.Open();
            string sql = "UPDATE data SET name = @name, email = @email, password = @password WHERE Id = @id";
            MySqlCommand cmd = new MySqlCommand(sql, Conn);

            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@password", password);

            cmd.ExecuteNonQuery();
            Conn.Close();
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Válasz menüpontot:");
            Console.WriteLine("1. Lekérdezés");
            Console.WriteLine("2. Beszúrás");
            Console.WriteLine("3. Módosítás");
            Console.WriteLine("4. Törlés");
            byte menu;
            do
            {
                menu = byte.Parse(Console.ReadLine());
            } while (menu < 1 || menu > 4);

            switch(menu)
            {
                case 1:
                    {
                        ReadData();
                        break;
                    }
                case 2:
                    {
                        Console.Write("Kérem a nevet:");
                        string name = Console.ReadLine();
                        Console.Write("Kérem az emailt:");
                        string email = Console.ReadLine();
                        Console.Write("Kérem a jelszot:");
                        string password = Console.ReadLine();

                        InsertData(name, email, password);
                        break;
                    }
                case 3:
                    {
                        Console.WriteLine("Kérem a módosítandó user id-jét:");
                        int id = int.Parse(Console.ReadLine());
                        Console.Write("Kérem a nevet:");
                        string name = Console.ReadLine();
                        Console.Write("Kérem az emailt:");
                        string email = Console.ReadLine();
                        Console.Write("Kérem a jelszot:");
                        string password = Console.ReadLine();

                        UpdateUser(id, name, email, password);
                        break;
                    }
                case 4:
                    {
                        Console.WriteLine("Kérem a törlendő user id-jét:");
                        int id = int.Parse(Console.ReadLine());
                        DeleteUser(id);
                        break;
                    }
            }
        }
    }
}