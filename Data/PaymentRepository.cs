using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using vrCar.Models;

namespace vrCar.Data
{
    /// <summary>Payments tablosu için ekleme ve listeleme.</summary>
    public class PaymentRepository
    {
        public List<Payment> GetAll()
        {
            var list = new List<Payment>();
            using var conn = Database.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
SELECT p.*, ('#' || p.ReservationId || ' - ' || cu.FullName) AS ReservationLabel
FROM Payments p
JOIN Reservations r ON r.Id = p.ReservationId
JOIN Customers cu ON cu.Id = r.CustomerId
ORDER BY p.Id DESC;";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(Map(reader));
            return list;
        }

        public void Insert(Payment p)
        {
            using var conn = Database.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
INSERT INTO Payments (ReservationId, Amount, Method, Status, PaidAt)
VALUES ($res, $amount, $method, $status, $paidAt);";
            cmd.Parameters.AddWithValue("$res", p.ReservationId);
            cmd.Parameters.AddWithValue("$amount", p.Amount);
            cmd.Parameters.AddWithValue("$method", p.Method.ToString());
            cmd.Parameters.AddWithValue("$status", p.Status.ToString());
            cmd.Parameters.AddWithValue("$paidAt", p.PaidAt.ToString("yyyy-MM-dd HH:mm"));
            cmd.ExecuteNonQuery();
        }

        private static Payment Map(SqliteDataReader r) => new Payment
        {
            Id = r.GetInt32(r.GetOrdinal("Id")),
            ReservationId = r.GetInt32(r.GetOrdinal("ReservationId")),
            Amount = (decimal)r.GetDouble(r.GetOrdinal("Amount")),
            Method = Enum.Parse<PaymentMethod>(r.GetString(r.GetOrdinal("Method"))),
            Status = Enum.Parse<PaymentStatus>(r.GetString(r.GetOrdinal("Status"))),
            PaidAt = DateTime.Parse(r.GetString(r.GetOrdinal("PaidAt"))),
            ReservationLabel = r.GetString(r.GetOrdinal("ReservationLabel"))
        };
    }
}
