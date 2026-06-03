using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using vrCar.Models;

namespace vrCar.Data
{
    /// <summary>Reservations tablosu için CRUD + araç/müşteri etiketli liste.</summary>
    public class ReservationRepository
    {
        private const string DateFmt = "yyyy-MM-dd";

        public List<Reservation> GetAll(ReservationStatus? status = null)
        {
            var list = new List<Reservation>();
            using var conn = Database.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
SELECT r.*, c.Brand || ' ' || c.Model || ' (' || c.PlateNumber || ')' AS CarLabel,
       cu.FullName AS CustomerLabel
FROM Reservations r
JOIN Cars c ON c.Id = r.CarId
JOIN Customers cu ON cu.Id = r.CustomerId" +
                (status.HasValue ? " WHERE r.Status = $st" : "") +
                " ORDER BY r.Id DESC;";
            if (status.HasValue)
                cmd.Parameters.AddWithValue("$st", status.Value.ToString());

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(Map(reader));
            return list;
        }

        public int Insert(Reservation res)
        {
            using var conn = Database.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
INSERT INTO Reservations (CarId, CustomerId, StartDate, EndDate, TotalPrice, Status)
VALUES ($car, $cust, $start, $end, $price, $status);
SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("$car", res.CarId);
            cmd.Parameters.AddWithValue("$cust", res.CustomerId);
            cmd.Parameters.AddWithValue("$start", res.StartDate.ToString(DateFmt));
            cmd.Parameters.AddWithValue("$end", res.EndDate.ToString(DateFmt));
            cmd.Parameters.AddWithValue("$price", res.TotalPrice);
            cmd.Parameters.AddWithValue("$status", res.Status.ToString());
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void UpdateStatus(int reservationId, ReservationStatus status)
        {
            using var conn = Database.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Reservations SET Status=$st WHERE Id=$id;";
            cmd.Parameters.AddWithValue("$st", status.ToString());
            cmd.Parameters.AddWithValue("$id", reservationId);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = Database.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Reservations WHERE Id=$id;";
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }

        private static Reservation Map(SqliteDataReader r) => new Reservation
        {
            Id = r.GetInt32(r.GetOrdinal("Id")),
            CarId = r.GetInt32(r.GetOrdinal("CarId")),
            CustomerId = r.GetInt32(r.GetOrdinal("CustomerId")),
            StartDate = DateTime.Parse(r.GetString(r.GetOrdinal("StartDate"))),
            EndDate = DateTime.Parse(r.GetString(r.GetOrdinal("EndDate"))),
            TotalPrice = (decimal)r.GetDouble(r.GetOrdinal("TotalPrice")),
            Status = Enum.Parse<ReservationStatus>(r.GetString(r.GetOrdinal("Status"))),
            CarLabel = r.GetString(r.GetOrdinal("CarLabel")),
            CustomerLabel = r.GetString(r.GetOrdinal("CustomerLabel"))
        };
    }
}
