using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace FinalsOOPproject
{
    public class UserAccount
    {
        public string Username { get; }
        public string PasswordHash { get; }

        public UserAccount(string username, string passwordHash)
        {
            Username = username;
            PasswordHash = passwordHash;
        }
    }

    public class UserManager
    {
        private const string FilePath = "users.txt";
        private readonly List<UserAccount> users = new();

        public void LoadUsers()
        {
            users.Clear();

            if (!File.Exists(FilePath))
            {
                return;
            }

            foreach (string line in File.ReadAllLines(FilePath))
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] parts = line.Split('|');
                if (parts.Length >= 2)
                {
                    users.Add(new UserAccount(parts[0], parts[1]));
                }
            }
        }

        public void SaveUsers()
        {
            IEnumerable<string> lines = users.Select(u => $"{u.Username}|{u.PasswordHash}");
            // Write to main file
            File.WriteAllLines(FilePath, lines);
        }

        public bool RegisterUser(string username, string password, out string error)
        {
            error = string.Empty;
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                error = "Username and password are required.";
                return false;
            }

            if (users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
            {
                error = "Username already exists.";
                return false;
            }

            string hash = HashPassword(password);
            users.Add(new UserAccount(username.Trim(), hash));
            SaveUsers();
            return true;
        }

        public bool TryAuthenticate(string username, string password, out string? actualUsername)
        {
            actualUsername = null;
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return false;
            }

            string hash = HashPassword(password);
            var match = users.FirstOrDefault(u =>
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                u.PasswordHash.Equals(hash, StringComparison.Ordinal));

            if (match != null)
            {
                actualUsername = match.Username;
                return true;
            }

            return false;
        }

        public bool HasUsers() => users.Count > 0;

        private static bool HasAnyNonEmptyLine(string path)
        {
            try
            {
                foreach (var line in File.ReadLines(path))
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        return true;
                    }
                }
            }
            catch
            {
                // Treat I/O problems as "no content"
            }

            return false;
        }

        private static string HashPassword(string password)
        {
            using SHA256 sha = SHA256.Create();
            byte[] bytes = Encoding.UTF8.GetBytes(password);
            byte[] hashBytes = sha.ComputeHash(bytes);
            return Convert.ToHexString(hashBytes);
        }
    }
}

