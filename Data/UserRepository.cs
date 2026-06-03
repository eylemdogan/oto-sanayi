using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using vrCar.Models;

namespace vrCar.Data
{
    /// <summary>Users tablosu: kimlik doğrulama ve kullanıcı yönetimi.</summary>
    public class UserRepository
    {
        /// <summary>Kullanıcı adı + parola doğrularsa kullanıcıyı, aksi halde null döner.</summary>
        public User ValidateLogin(string username, string password)
        {
            var user = GetByUsername(username);
            if (user == null) return null;
            return PasswordHasher.Verify(password, user.PasswordHash) ? user : null;
        }

        public User GetByUsername(string username)
        {
            using var conn = Database.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Users WHERE Username = $u;";
            cmd.Parameters.AddWithValue("$u", (username ?? "").Trim());
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public List<User> GetAll()
        {
            var list = new List<User>();
            using var conn = Database.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Users ORDER BY Id;";
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        /// <summary>Yeni kullanıcı ekler. Parola hash'lenerek saklanır.</summary>
        public void Insert(User user, string plainPassword)
        {
            if (string.IsNullOrWhiteSpace(plainPassword) || plainPassword.Length < 4)
                throw new ArgumentException("Parola en az 4 karakter olmalı.");

            using var conn = Database.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
INSERT INTO Users (Username, PasswordHash, FullName, Role)
VALUES ($u, $p, $f, $r);";
            cmd.Parameters.AddWithValue("$u", user.Username);
            cmd.Parameters.AddWithValue("$p", PasswordHasher.Hash(plainPassword));
            cmd.Parameters.AddWithValue("$f", user.FullName);
            cmd.Parameters.AddWithValue("$r", user.Role);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = Database.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Users WHERE Id = $id;";
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }

        public int CountAll()
        {
            using var conn = Database.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Users;";
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private static User Map(SqliteDataReader r) => new User
        {
            Id = r.GetInt32(r.GetOrdinal("Id")),
            Username = r.GetString(r.GetOrdinal("Username")),
            PasswordHash = r.GetString(r.GetOrdinal("PasswordHash")),
            FullName = r.GetString(r.GetOrdinal("FullName")),
            Role = r.GetString(r.GetOrdinal("Role"))
        };
    }
}
