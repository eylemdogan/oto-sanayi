using System;
using System.IO;
using Microsoft.Data.Sqlite;
using vrCar.Models;

namespace vrCar.Data
{
    /// <summary>
    /// SQLite bağlantısı, tablo oluşturma ve ilk veri (seed) işlerini yönetir.
    /// </summary>
    public static class Database
    {
        // Uygulamanın çalıştığı klasörde vrcar.db dosyası tutulur.
        private static readonly string DbPath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "vrcar.db");

        public static string ConnectionString => $"Data Source={DbPath}";

        public static SqliteConnection GetConnection()
        {
            var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            // Foreign key kısıtlarını etkinleştir.
            using (var pragma = conn.CreateCommand())
            {
                pragma.CommandText = "PRAGMA foreign_keys = ON;";
                pragma.ExecuteNonQuery();
            }
            return conn;
        }

        /// <summary>Tablolar yoksa oluşturur, araç tablosu boşsa örnek veri ekler.</summary>
        public static void Initialize()
        {
            using var conn = GetConnection();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
CREATE TABLE IF NOT EXISTS Users (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Username TEXT NOT NULL UNIQUE,
    PasswordHash TEXT NOT NULL,
    FullName TEXT NOT NULL,
    Role TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS Cars (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    CarType TEXT NOT NULL,
    Brand TEXT NOT NULL,
    Model TEXT NOT NULL,
    ModelYear INTEGER NOT NULL,
    PlateNumber TEXT NOT NULL UNIQUE,
    DailyRate REAL NOT NULL,
    Status TEXT NOT NULL,
    SeatCount INTEGER NULL,
    HasFourWheelDrive INTEGER NULL,
    CargoCapacity REAL NULL
);

CREATE TABLE IF NOT EXISTS Customers (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    FullName TEXT NOT NULL,
    NationalId TEXT NOT NULL,
    Phone TEXT NOT NULL,
    Email TEXT NOT NULL,
    LicenseNumber TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS Reservations (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    CarId INTEGER NOT NULL,
    CustomerId INTEGER NOT NULL,
    StartDate TEXT NOT NULL,
    EndDate TEXT NOT NULL,
    TotalPrice REAL NOT NULL,
    Status TEXT NOT NULL,
    FOREIGN KEY (CarId) REFERENCES Cars(Id),
    FOREIGN KEY (CustomerId) REFERENCES Customers(Id)
);

CREATE TABLE IF NOT EXISTS Payments (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    ReservationId INTEGER NOT NULL,
    Amount REAL NOT NULL,
    Method TEXT NOT NULL,
    Status TEXT NOT NULL,
    PaidAt TEXT NOT NULL,
    FOREIGN KEY (ReservationId) REFERENCES Reservations(Id)
);";
                cmd.ExecuteNonQuery();
            }

            // Kullanıcılar (yalnızca tablo boşsa): admin + birkaç personel
            if (IsEmpty(conn, "Users")) SeedUsers(conn);

            // Örnek araçlar (yalnızca tablo boşsa)
            if (IsEmpty(conn, "Cars")) SeedCars(conn);

            // Örnek müşteriler (yalnızca tablo boşsa)
            if (IsEmpty(conn, "Customers")) SeedCustomers(conn);

            // Örnek rezervasyon + ödemeler (araç/müşteri var ve rezervasyon yoksa).
            // Repository/model kullanır → fiyatlar polimorfik CalculatePrice ile tutarlı olur.
            if (IsEmpty(conn, "Reservations")) SeedReservations();
        }

        private static bool IsEmpty(SqliteConnection conn, string table)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = $"SELECT COUNT(*) FROM {table};";
            return (long)cmd.ExecuteScalar() == 0;
        }

        private static void SeedUsers(SqliteConnection conn)
        {
            void Add(string username, string password, string fullName, string role)
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"
INSERT INTO Users (Username, PasswordHash, FullName, Role) VALUES ($u, $p, $f, $r);";
                cmd.Parameters.AddWithValue("$u", username);
                cmd.Parameters.AddWithValue("$p", PasswordHasher.Hash(password));
                cmd.Parameters.AddWithValue("$f", fullName);
                cmd.Parameters.AddWithValue("$r", role);
                cmd.ExecuteNonQuery();
            }
            Add("admin", "admin123", "Sistem Yöneticisi", "Admin");
            Add("mehmet", "mehmet123", "Mehmet Kaya", "Personel");
            Add("zeynep", "zeynep123", "Zeynep Arslan", "Personel");
        }

        private static void SeedCars(SqliteConnection conn)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
INSERT INTO Cars (CarType, Brand, Model, ModelYear, PlateNumber, DailyRate, Status, SeatCount, HasFourWheelDrive, CargoCapacity) VALUES
-- Sedan
('Sedan','Toyota','Corolla',2022,'34ABC001',1200,'Available',5,NULL,NULL),
('Sedan','Honda','Civic',2021,'34ABC002',1300,'Available',5,NULL,NULL),
('Sedan','Renault','Megane',2023,'06SDN101',1100,'Available',5,NULL,NULL),
('Sedan','Volkswagen','Passat',2022,'35SDN102',1600,'Available',5,NULL,NULL),
('Sedan','Ford','Focus',2020,'34SDN103',1000,'Available',5,NULL,NULL),
('Sedan','Hyundai','Elantra',2023,'16SDN104',1250,'Available',5,NULL,NULL),
('Sedan','Skoda','Octavia',2021,'06SDN105',1350,'Available',5,NULL,NULL),
('Sedan','Fiat','Egea',2022,'35SDN106',950,'Available',5,NULL,NULL),
-- SUV
('SUV','Volkswagen','Tiguan',2023,'06SUV010',2000,'Available',NULL,1,NULL),
('SUV','Hyundai','Tucson',2022,'06SUV011',1900,'Available',NULL,0,NULL),
('SUV','Nissan','Qashqai',2021,'34SUV012',1800,'Available',NULL,0,NULL),
('SUV','Jeep','Compass',2023,'34SUV013',2300,'Available',NULL,1,NULL),
('SUV','Toyota','RAV4',2022,'35SUV014',2200,'Available',NULL,1,NULL),
('SUV','Kia','Sportage',2021,'06SUV015',1850,'Available',NULL,0,NULL),
('SUV','BMW','X3',2023,'34SUV016',3000,'Available',NULL,1,NULL),
('SUV','Dacia','Duster',2020,'16SUV017',1500,'Available',NULL,0,NULL),
-- Truck
('Truck','Ford','Cargo',2020,'35TRK020',2500,'Available',NULL,NULL,5),
('Truck','Mercedes','Actros',2021,'35TRK021',3200,'Available',NULL,NULL,10),
('Truck','Volvo','FH',2022,'34TRK022',3500,'Available',NULL,NULL,12),
('Truck','Scania','R450',2021,'06TRK023',3300,'Available',NULL,NULL,11),
('Truck','MAN','TGX',2020,'35TRK024',3100,'Available',NULL,NULL,9),
('Truck','Iveco','Stralis',2019,'16TRK025',2800,'Available',NULL,NULL,7),
('Truck','Renault','T',2022,'34TRK026',3000,'Available',NULL,NULL,8),
('Truck','DAF','XF',2021,'06TRK027',2900,'Available',NULL,NULL,8);";
            cmd.ExecuteNonQuery();
        }

        private static void SeedCustomers(SqliteConnection conn)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
INSERT INTO Customers (FullName, NationalId, Phone, Email, LicenseNumber) VALUES
('Ahmet Yılmaz','10000000001','0532 111 1001','ahmet.yilmaz@mail.com','B100001'),
('Ayşe Demir','10000000002','0533 111 1002','ayse.demir@mail.com','B100002'),
('Mehmet Çelik','10000000003','0534 111 1003','mehmet.celik@mail.com','B100003'),
('Fatma Şahin','10000000004','0535 111 1004','fatma.sahin@mail.com','B100004'),
('Mustafa Kaya','10000000005','0536 111 1005','mustafa.kaya@mail.com','B100005'),
('Emine Yıldız','10000000006','0537 111 1006','emine.yildiz@mail.com','B100006'),
('Ali Aydın','10000000007','0538 111 1007','ali.aydin@mail.com','B100007'),
('Hatice Öztürk','10000000008','0539 111 1008','hatice.ozturk@mail.com','B100008'),
('Hüseyin Arslan','10000000009','0541 111 1009','huseyin.arslan@mail.com','B100009'),
('Zeynep Doğan','10000000010','0542 111 1010','zeynep.dogan@mail.com','B100010'),
('İbrahim Kılıç','10000000011','0543 111 1011','ibrahim.kilic@mail.com','B100011'),
('Elif Aslan','10000000012','0544 111 1012','elif.aslan@mail.com','B100012'),
('Osman Çetin','10000000013','0545 111 1013','osman.cetin@mail.com','B100013'),
('Meryem Korkmaz','10000000014','0546 111 1014','meryem.korkmaz@mail.com','B100014'),
('Yusuf Erdoğan','10000000015','0547 111 1015','yusuf.erdogan@mail.com','B100015'),
('Hülya Koç','10000000016','0548 111 1016','hulya.koc@mail.com','B100016'),
('Murat Özdemir','10000000017','0549 111 1017','murat.ozdemir@mail.com','B100017'),
('Sevgi Şen','10000000018','0551 111 1018','sevgi.sen@mail.com','B100018');";
            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Örnek rezervasyon ve ödemeleri model/repository üzerinden oluşturur.
        /// Tutarlar aracın polimorfik CalculatePrice metoduyla hesaplanır.
        /// </summary>
        private static void SeedReservations()
        {
            var carRepo = new CarRepository();
            var custRepo = new CustomerRepository();
            var resRepo = new ReservationRepository();
            var payRepo = new PaymentRepository();

            var cars = carRepo.GetAll();
            var customers = custRepo.GetAll();
            if (cars.Count == 0 || customers.Count == 0) return;

            var today = DateTime.Today;

            // (araçIndex, müşteriIndex, başlangıçGünOfseti, gün, durum, ödemeYöntemi)
            var plan = new (int car, int cust, int startOffset, int days, ReservationStatus status, PaymentMethod method)[]
            {
                // Aktif (araç kirada olur)
                (2, 0, -3, 5, ReservationStatus.Active, PaymentMethod.Cash),
                (10, 3, -1, 7, ReservationStatus.Active, PaymentMethod.Cash),
                (12, 5, -2, 3, ReservationStatus.Active, PaymentMethod.Cash),
                (19, 8, -4, 10, ReservationStatus.Active, PaymentMethod.Cash),
                (5, 11, 0, 4, ReservationStatus.Active, PaymentMethod.Cash),
                // Tamamlanmış (ödeme kaydı oluşur, araç müsait kalır)
                (0, 1, -20, 4, ReservationStatus.Completed, PaymentMethod.Cash),
                (8, 2, -15, 6, ReservationStatus.Completed, PaymentMethod.CreditCard),
                (16, 4, -30, 7, ReservationStatus.Completed, PaymentMethod.CreditCard),
                (3, 6, -12, 3, ReservationStatus.Completed, PaymentMethod.Cash),
                (14, 7, -25, 5, ReservationStatus.Completed, PaymentMethod.CreditCard),
                (17, 9, -40, 8, ReservationStatus.Completed, PaymentMethod.Cash),
                (6, 10, -10, 2, ReservationStatus.Completed, PaymentMethod.Cash),
                // İptal (araç müsait kalır)
                (1, 12, -8, 5, ReservationStatus.Cancelled, PaymentMethod.Cash),
                (21, 13, -6, 4, ReservationStatus.Cancelled, PaymentMethod.Cash),
            };

            foreach (var p in plan)
            {
                if (p.car >= cars.Count || p.cust >= customers.Count) continue;
                var car = cars[p.car];
                var customer = customers[p.cust];
                var start = today.AddDays(p.startOffset);

                var res = new Reservation
                {
                    CarId = car.Id,
                    CustomerId = customer.Id,
                    StartDate = start,
                    EndDate = start.AddDays(p.days),
                    Status = p.status
                };
                res.ApplyPrice(car); // polimorfik fiyat
                int resId = resRepo.Insert(res);

                if (p.status == ReservationStatus.Active)
                {
                    carRepo.UpdateStatus(car.Id, CarStatus.Rented);
                }
                else if (p.status == ReservationStatus.Completed)
                {
                    payRepo.Insert(new Payment
                    {
                        ReservationId = resId,
                        Amount = res.TotalPrice,
                        Method = p.method,
                        Status = PaymentStatus.Paid,
                        PaidAt = start.AddDays(p.days)
                    });
                }
            }
        }
    }
}
