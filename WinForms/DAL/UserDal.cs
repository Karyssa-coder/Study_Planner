using Microsoft.Data.SqlClient;
using WinForms.Models;

namespace WinForms.DAL
{
    public class UserDAL
    {
        public int Count()
        {
            using SqlConnection conn = Db.Open();
            using SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Users", conn);
            return (int)cmd.ExecuteScalar();
        }

        public UserAccount? GetByUsername(string username)
        {
            using SqlConnection conn = Db.Open();
            using SqlCommand cmd = new SqlCommand(
                "SELECT UserId, Username, PasswordHash FROM Users WHERE Username = @u", conn);
            cmd.Parameters.AddWithValue("@u", username);

            using SqlDataReader r = cmd.ExecuteReader();
            if (!r.Read())
                return null;

            return new UserAccount
            {
                Id = r.GetInt32(0),
                Username = r.GetString(1),
                PasswordHash = r.GetString(2)
            };
        }

        public void Insert(string username, string passwordHash)
        {
            using SqlConnection conn = Db.Open();
            using SqlCommand cmd = new SqlCommand(
                "INSERT INTO Users (Username, PasswordHash) VALUES (@u, @h)", conn);
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@h", passwordHash);
            cmd.ExecuteNonQuery();
        }
    }
}