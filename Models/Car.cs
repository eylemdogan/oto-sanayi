using System;

namespace vrCar.Models
{
    /// <summary>
    /// Soyut araç sınıfı.
    /// - Encapsulation: alanlar private, dışarıya doğrulamalı property'lerle açılır.
    /// - Polimorfizm: CalculatePrice her alt tipte farklı override edilir.
    /// </summary>
    public abstract class Car
    {
        private int _modelYear;
        private decimal _dailyRate;
        private string _plateNumber;
        private string _brand;
        private string _model;

        public int Id { get; set; }

        public string Brand
        {
            get => _brand;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Marka boş olamaz.");
                _brand = value.Trim();
            }
        }

        public string Model
        {
            get => _model;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Model boş olamaz.");
                _model = value.Trim();
            }
        }

        public int ModelYear
        {
            get => _modelYear;
            set
            {
                if (value < 1990 || value > DateTime.Now.Year + 1)
                    throw new ArgumentException($"Model yılı 1990 ile {DateTime.Now.Year + 1} arasında olmalı.");
                _modelYear = value;
            }
        }

        public string PlateNumber
        {
            get => _plateNumber;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Plaka boş olamaz.");
                _plateNumber = value.Trim().ToUpperInvariant();
            }
        }

        public decimal DailyRate
        {
            get => _dailyRate;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Günlük ücret sıfırdan büyük olmalı.");
                _dailyRate = value;
            }
        }

        public CarStatus Status { get; set; } = CarStatus.Available;

        /// <summary>Veritabanı discriminator'ı ve UI etiketleri için araç tipi.</summary>
        public abstract CarType Type { get; }

        /// <summary>
        /// Polimorfik fiyat hesabı: her araç tipi kendi kuralını uygular.
        /// </summary>
        public abstract decimal CalculatePrice(int days);

        public override string ToString() => $"{Brand} {Model} ({PlateNumber})";
    }
}
