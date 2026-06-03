using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using vrCar.Models;

namespace vrCar.Data
{
    /// <summary>Cars tablosu için CRUD. Okumada CarType'a göre doğru alt sınıfa map eder.</summary>
    public class CarRepository
    {
        public List<Car> GetAll(bool onlyAvailable = false)
        {
            var list = new List<Car>();
            using var conn = Database.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Cars" +
                              (onlyAvailable ? " WHERE Status = 'Available'" : "") +
                              " ORDER BY Id;";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(MapCar(reader));
            return list;
        }

        public Car GetById(int id)
        {
            using var conn = Database.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Cars WHERE Id = $id;";
            cmd.Parameters.AddWithValue("$id", id);
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? MapCar(reader) : null;
        }

        public void Insert(Car car)
        {
            using var conn = Database.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
INSERT INTO Cars (CarType, Brand, Model, ModelYear, PlateNumber, DailyRate, Status, SeatCount, HasFourWheelDrive, CargoCapacity)
VALUES ($type, $brand, $model, $year, $plate, $rate, $status, $seat, $fwd, $cargo);";
            BindCarParams(cmd, car);
            cmd.ExecuteNonQuery();
        }

        public void Update(Car car)
        {
            using var conn = Database.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
UPDATE Cars SET CarType=$type, Brand=$brand, Model=$model, ModelYear=$year,
    PlateNumber=$plate, DailyRate=$rate, Status=$status,
    SeatCount=$seat, HasFourWheelDrive=$fwd, CargoCapacity=$cargo
WHERE Id=$id;";
            BindCarParams(cmd, car);
            cmd.Parameters.AddWithValue("$id", car.Id);
            cmd.ExecuteNonQuery();
        }

        public void UpdateStatus(int carId, CarStatus status)
        {
            using var conn = Database.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Cars SET Status=$status WHERE Id=$id;";
            cmd.Parameters.AddWithValue("$status", status.ToString());
            cmd.Parameters.AddWithValue("$id", carId);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = Database.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Cars WHERE Id=$id;";
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }

        // --- yardımcılar ---

        private static void BindCarParams(SqliteCommand cmd, Car car)
        {
            cmd.Parameters.AddWithValue("$type", car.Type.ToString());
            cmd.Parameters.AddWithValue("$brand", car.Brand);
            cmd.Parameters.AddWithValue("$model", car.Model);
            cmd.Parameters.AddWithValue("$year", car.ModelYear);
            cmd.Parameters.AddWithValue("$plate", car.PlateNumber);
            cmd.Parameters.AddWithValue("$rate", car.DailyRate);
            cmd.Parameters.AddWithValue("$status", car.Status.ToString());

            object seat = DBNull.Value, fwd = DBNull.Value, cargo = DBNull.Value;
            switch (car)
            {
                case Sedan s: seat = s.SeatCount; break;
                case SUV u: fwd = u.HasFourWheelDrive ? 1 : 0; break;
                case Truck t: cargo = t.CargoCapacity; break;
            }
            cmd.Parameters.AddWithValue("$seat", seat);
            cmd.Parameters.AddWithValue("$fwd", fwd);
            cmd.Parameters.AddWithValue("$cargo", cargo);
        }

        // CarType discriminator'ına göre doğru alt sınıfı üretir (okuma tarafı polimorfizm).
        private static Car MapCar(SqliteDataReader r)
        {
            string type = r.GetString(r.GetOrdinal("CarType"));
            Car car = type switch
            {
                "Sedan" => new Sedan
                {
                    SeatCount = r.IsDBNull(r.GetOrdinal("SeatCount")) ? 5 : r.GetInt32(r.GetOrdinal("SeatCount"))
                },
                "SUV" => new SUV
                {
                    HasFourWheelDrive = !r.IsDBNull(r.GetOrdinal("HasFourWheelDrive"))
                                        && r.GetInt32(r.GetOrdinal("HasFourWheelDrive")) == 1
                },
                "Truck" => new Truck
                {
                    CargoCapacity = r.IsDBNull(r.GetOrdinal("CargoCapacity")) ? 0m
                                    : (decimal)r.GetDouble(r.GetOrdinal("CargoCapacity"))
                },
                _ => throw new InvalidOperationException($"Bilinmeyen araç tipi: {type}")
            };

            car.Id = r.GetInt32(r.GetOrdinal("Id"));
            car.Brand = r.GetString(r.GetOrdinal("Brand"));
            car.Model = r.GetString(r.GetOrdinal("Model"));
            car.ModelYear = r.GetInt32(r.GetOrdinal("ModelYear"));
            car.PlateNumber = r.GetString(r.GetOrdinal("PlateNumber"));
            car.DailyRate = (decimal)r.GetDouble(r.GetOrdinal("DailyRate"));
            car.Status = Enum.Parse<CarStatus>(r.GetString(r.GetOrdinal("Status")));
            return car;
        }
    }
}
