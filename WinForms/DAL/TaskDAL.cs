using Microsoft.Data.SqlClient;
using WinForms.Models;

namespace WinForms.DAL
{
    public class TaskDAL
    {
        public List<TaskItem> GetAll(int userId, string category)
        {
            var list = new List<TaskItem>();

            using SqlConnection conn = Db.Open();
            using SqlCommand cmd = new SqlCommand(@"
                SELECT TaskId, Name, Subject, Deadline, IsCompleted, Note
                FROM Tasks
                WHERE UserId = @uid AND Category = @cat
                ORDER BY Deadline", conn);
            cmd.Parameters.AddWithValue("@uid", userId);
            cmd.Parameters.AddWithValue("@cat", category);

            using SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new TaskItem
                {
                    Id = r.GetInt32(0),
                    Name = r.GetString(1),
                    Subject = r.IsDBNull(2) ? "" : r.GetString(2),
                    Deadline = r.GetDateTime(3),
                    IsCompleted = r.GetBoolean(4),
                    Note = r.IsDBNull(5) ? "" : r.GetString(5)
                });
            }
            return list;
        }

        public void Insert(int userId, string category, TaskItem item)
        {
            using SqlConnection conn = Db.Open();
            using SqlCommand cmd = new SqlCommand(@"
                INSERT INTO Tasks (UserId, Category, Name, Subject, Deadline, IsCompleted, Note)
                OUTPUT INSERTED.TaskId
                VALUES (@uid, @cat, @name, @subject, @deadline, @done, @note);", conn);
            cmd.Parameters.AddWithValue("@uid", userId);
            cmd.Parameters.AddWithValue("@cat", category);
            cmd.Parameters.AddWithValue("@name", item.Name);
            cmd.Parameters.AddWithValue("@subject", item.Subject);
            cmd.Parameters.AddWithValue("@deadline", item.Deadline.Date);
            cmd.Parameters.AddWithValue("@done", item.IsCompleted);
            cmd.Parameters.AddWithValue("@note", item.Note);

            item.Id = (int)cmd.ExecuteScalar();
        }

        public void Update(int userId, string category, TaskItem item)
        {
            using SqlConnection conn = Db.Open();
            using SqlCommand cmd = new SqlCommand(@"
                UPDATE Tasks
                SET Name = @name, Subject = @subject, Deadline = @deadline, Note = @note
                WHERE TaskId = @id AND UserId = @uid AND Category = @cat", conn);
            cmd.Parameters.AddWithValue("@id", item.Id);
            cmd.Parameters.AddWithValue("@uid", userId);
            cmd.Parameters.AddWithValue("@cat", category);
            cmd.Parameters.AddWithValue("@name", item.Name);
            cmd.Parameters.AddWithValue("@subject", item.Subject);
            cmd.Parameters.AddWithValue("@deadline", item.Deadline.Date);
            cmd.Parameters.AddWithValue("@note", item.Note);
            cmd.ExecuteNonQuery();
        }

        public void SetCompleted(int userId, string category, int id, bool completed)
        {
            using SqlConnection conn = Db.Open();
            using SqlCommand cmd = new SqlCommand(@"
                UPDATE Tasks SET IsCompleted = @done
                WHERE TaskId = @id AND UserId = @uid AND Category = @cat", conn);
            cmd.Parameters.AddWithValue("@done", completed);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@uid", userId);
            cmd.Parameters.AddWithValue("@cat", category);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int userId, string category, int id)
        {
            using SqlConnection conn = Db.Open();
            using SqlCommand cmd = new SqlCommand(@"
                DELETE FROM Tasks
                WHERE TaskId = @id AND UserId = @uid AND Category = @cat", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@uid", userId);
            cmd.Parameters.AddWithValue("@cat", category);
            cmd.ExecuteNonQuery();
        }
    }
}