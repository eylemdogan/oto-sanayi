using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using vrCar.Models;

namespace vrCar.Data
{
    /// <summary>Customers tablosu için CRUD.</summary>
    public class CustomerRepository
    {
        public List<Customer> GetAll()
        {
            var list = new List<Customer>();
            using var conn = Database.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Customers ORDER BY Id;";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(Map(reader));
            return list;
        }

        public void Insert(Customer c)
        {
            using var conn = Database.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
INSERT INTO Customers (FullName, NationalId, Phone, Email, LicenseNumber)
VALUES ($name, $tc, $phone, $email, $lic);";
            Bind(cmd, c);
            cmd.ExecuteNonQuery();
        }

        public void Update(Customer c)
        {
            using var conn = Database.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
UPDATE Customers SET FullName=$name, NationalId=$tc, Phone=$phone, Email=$email, LicenseNumber=$lic
WHERE Id=$id;";
            Bind(cmd, c);
            cmd.Parameters.AddWithValue("$id", c.Id);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = Database.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Customers WHERE Id=$id;";
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }

        private static void Bind(SqliteCommand cmd, Customer c)
        {
            cmd.Parameters.AddWithValue("$name", c.FullName);
            cmd.Parameters.AddWithValue("$tc", c.NationalId);
            cmd.Parameters.AddWithValue("$phone", c.Phone);
            cmd.Parameters.AddWithValue("$email", c.Email);
            cmd.Parameters.AddWithValue("$lic", c.LicenseNumber);
        }

        private static Customer Map(SqliteDataReader r) => new Customer
        {
            Id = r.GetInt32(r.GetOrdinal("Id")),
            FullName = r.GetString(r.GetOrdinal("FullName")),
            NationalId = r.GetString(r.GetOrdinal("NationalId")),
            Phone = r.GetString(r.GetOrdinal("Phone")),
            Email = r.GetString(r.GetOrdinal("Email")),
            LicenseNumber = r.GetString(r.GetOrdinal("LicenseNumber"))
        };
    }
}
