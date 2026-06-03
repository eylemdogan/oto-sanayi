using System;

namespace vrCar.Models
{
    /// <summary>Sistem kullanıcısı (giriş yapan personel/yönetici).</summary>
    public class User
    {
        private string _username;
        private string _fullName;

        public int Id { get; set; }

        public string Username
        {
            get => _username;
            set
            {
                var v = (value ?? "").Trim();
                if (v.Length < 3)
                    throw new ArgumentException("Kullanıcı adı en az 3 karakter olmalı.");
                _username = v;
            }
        }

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

        // Saklanan parola hash'i (PBKDF2). Düz parola hiçbir yerde tutulmaz.
        public string PasswordHash { get; set; }

        // "Admin" veya "Personel"
        public string Role { get; set; } = "Personel";

        public bool IsAdmin => string.Equals(Role, "Admin", StringComparison.OrdinalIgnoreCase);

        public override string ToString() => $"{FullName} ({Username})";
    }
}
