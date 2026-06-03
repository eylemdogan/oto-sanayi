using System;
using System.Text.RegularExpressions;

namespace vrCar.Models
{
    /// <summary>
    /// Müşteri. Encapsulation: TC, telefon ve e-posta doğrulamalı property'lerle saklanır.
    /// </summary>
    public class Customer
    {
        private string _fullName;
        private string _nationalId;
        private string _phone;
        private string _email;
        private string _licenseNumber;

        public int Id { get; set; }

        public string FullName
        {
            get => _fullName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Ad Soyad boş olamaz.");
                _fullName = value.Trim();
            }
        }

        public string NationalId
        {
            get => _nationalId;
            set
            {
                var v = (value ?? "").Trim();
                if (v.Length != 11 || !Regex.IsMatch(v, @"^\d{11}$"))
                    throw new ArgumentException("TC Kimlik No 11 haneli rakam olmalı.");
                _nationalId = v;
            }
        }

        public string Phone
        {
            get => _phone;
            set
            {
                var v = (value ?? "").Trim();
                if (!Regex.IsMatch(v, @"^[0-9\s\+\-\(\)]{7,20}$"))
                    throw new ArgumentException("Geçerli bir telefon numarası girin.");
                _phone = v;
            }
        }

        public string Email
        {
            get => _email;
            set
            {
                var v = (value ?? "").Trim();
                if (!Regex.IsMatch(v, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    throw new ArgumentException("Geçerli bir e-posta adresi girin.");
                _email = v;
            }
        }

        public string LicenseNumber
        {
            get => _licenseNumber;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Ehliyet No boş olamaz.");
                _licenseNumber = value.Trim();
            }
        }

        public override string ToString() => $"{FullName} ({NationalId})";
    }
}
