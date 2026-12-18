using Microsoft.Data.SqlClient;
using WinForms.Models;

namespace WinForms.DAL
{
    public class ReviewDAL
    {
        public List<ReviewItem> GetAll(int userId)
        {
            var list = new List<ReviewItem>();

            using SqlConnection conn = Db.Open();
            using SqlCommand cmd = new SqlCommand(@"
                SELECT ReviewId, Type, Topic, Subject, ReviewDate, Notes
                FROM ReviewItems
                WHERE UserId = @uid
                ORDER BY ReviewDate", conn);
            cmd.Parameters.AddWithValue("@uid", userId);

            using SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new ReviewItem
                {
                    Id = r.GetInt32(0),
                    Type = r.GetString(1),
                    Topic = r.GetString(2),
                    Subject = r.IsDBNull(3) ? "" : r.GetString(3),
                    Date = r.GetDateTime(4),
                    Notes = r.IsDBNull(5) ? "" : r.GetString(5)
                });
            }
            return list;
        }

        public void Insert(int userId, ReviewItem item)
        {
            using SqlConnection conn = Db.Open();
            using SqlCommand cmd = new SqlCommand(@"
                INSERT INTO ReviewItems (UserId, Type, Topic, Subject, ReviewDate, Notes)
                OUTPUT INSERTED.ReviewId
                VALUES (@uid, @type, @topic, @subject, @date, @notes);", conn);
            AddValues(cmd, userId, item);

            item.Id = (int)cmd.ExecuteScalar();
        }

        public void Update(int userId, ReviewItem item)
        {
            using SqlConnection conn = Db.Open();
            using SqlCommand cmd = new SqlCommand(@"
                UPDATE ReviewItems
                SET Type = @type, Topic = @topic, Subject = @subject, ReviewDate = @date, Notes = @notes
                WHERE ReviewId = @id AND UserId = @uid", conn);
            AddValues(cmd, userId, item);
            cmd.Parameters.AddWithValue("@id", item.Id);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int userId, int id)
        {
            using SqlConnection conn = Db.Open();
            using SqlCommand cmd = new SqlCommand(
                "DELETE FROM ReviewItems WHERE ReviewId = @id AND UserId = @uid", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@uid", userId);
            cmd.ExecuteNonQuery();
        }

        private static void AddValues(SqlCommand cmd, int userId, ReviewItem item)
        {
            cmd.Parameters.AddWithValue("@uid", userId);
            cmd.Parameters.AddWithValue("@type", item.Type);
            cmd.Parameters.AddWithValue("@topic", item.Topic);
            cmd.Parameters.AddWithValue("@subject", item.Subject);
            cmd.Parameters.AddWithValue("@date", item.Date.Date);
            cmd.Parameters.AddWithValue("@notes", item.Notes);
        }
    }
}