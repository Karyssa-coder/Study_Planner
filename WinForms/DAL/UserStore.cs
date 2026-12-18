using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace WinForms.DAL
{

    public class UserAccount
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public static class UserStore
    {
        private static readonly string _filePath =
            Path.Combine(AppContext.BaseDirectory, "users.json");

        private static List<UserAccount> users = Load();

        private static List<UserAccount> Load()
        {
            if (!File.Exists(_filePath))
            {
                // First run: create the two accounts from your console version
                var defaults = new List<UserAccount>
                {
                    new UserAccount { Username = "karys", Password = "1234" },
                    new UserAccount { Username = "cellar", Password = "abcd" }
                };
                File.WriteAllText(_filePath, JsonSerializer.Serialize(defaults, new JsonSerializerOptions { WriteIndented = true }));
                return defaults;
            }

            string json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<UserAccount>>(json) ?? new List<UserAccount>();
        }

        private static void Save()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(_filePath, JsonSerializer.Serialize(users, options));
        }

        public static bool IsValid(string username, string password)
        {
            return users.Any(u => u.Username == username && u.Password == password);
        }

        public static bool UsernameExists(string username)
        {
            return users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }

        public static void Add(string username, string password)
        {
            users.Add(new UserAccount { Username = username, Password = password });
            Save();
        }
    }
}