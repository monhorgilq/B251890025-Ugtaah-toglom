using MySql.Data.MySqlClient;

namespace HangmanGame
{
    internal static class Db
    {
        const string Holbolt = "server=localhost;user=hangman_user;password=Hangman2026;database=hangman_db;charset=utf8mb4;";

        public static void UgNemeh(string ug, string sedev)
        {
            using (var c = new MySqlConnection(Holbolt))
            {
                c.Open();
                var cmd = new MySqlCommand("INSERT INTO ugnuud (ug, sedev) VALUES (@u, @s)", c);
                cmd.Parameters.AddWithValue("@u", ug);
                cmd.Parameters.AddWithValue("@s", sedev);
                cmd.ExecuteNonQuery();
            }
        }

        public static string JuramUg(string sedev)
        {
            using (var c = new MySqlConnection(Holbolt))
            {
                c.Open();
                var cmd = new MySqlCommand("SELECT ug FROM ugnuud WHERE sedev=@s ORDER BY RAND() LIMIT 1", c);
                cmd.Parameters.AddWithValue("@s", sedev);
                return cmd.ExecuteScalar() as string;
            }
        }
    }
}