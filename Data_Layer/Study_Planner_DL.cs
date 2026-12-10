using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace Study_Planner_DL
{
    public class UserData
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }






    public class UserRepository
    {
        private readonly string _filePath;
        private readonly List<UserData> _users;

        public UserRepository(string? filePath = null)
        {
            _filePath = filePath ?? Path.Combine(AppContext.BaseDirectory, "users.json");
            _users = Load();
        }

        public int Count => _users.Count;

        public UserData? GetByUsername(string username)
        {
            return _users.FirstOrDefault(u =>
                string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase));
        }

        // Replaces the dictionary check in the console app's ProcessLogin
        public bool IsValidLogin(string username, string password)
        {
            UserData? user = GetByUsername(username);
            return user != null && user.Password == password;
        }

        public bool Add(UserData? user)
        {
            if (user == null || string.IsNullOrWhiteSpace(user.Username) ||
                GetByUsername(user.Username) != null)
            {
                return false;
            }

            _users.Add(user);
            Save();
            return true;
        }

        private List<UserData> Load()
        {
            if (!File.Exists(_filePath))
            {
                return new List<UserData>();
            }

            string json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<UserData>>(json) ?? new List<UserData>();
        }

        private void Save()
        {
            string json = JsonSerializer.Serialize(_users, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }
    }






    public enum StudyItemType
    {
        Assignment,
        Project,
        Activity,
        QuizReviewer,
        ExamReviewer
    }





    public class StudyItem
    {
        public int Id { get; set; }
        public string Owner { get; set; } = string.Empty;
        public StudyItemType Type { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime? DueDate { get; set; }
        public bool IsDone { get; set; }
    }







}
