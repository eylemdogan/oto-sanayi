using System;

namespace vrCar.Models
{
    /// <summary>
    /// Rezervasyon. Toplam fiyat, aracın polimorfik CalculatePrice metoduyla hesaplanır.
    /// </summary>
    public class Reservation
    {
        public int Id { get; set; }
        public int CarId { get; set; }
        public int CustomerId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalPrice { get; set; }
        public ReservationStatus Status { get; set; } = ReservationStatus.Active;

        // Listelemede kolaylık için (DB join ile doldurulur).
        public string CarLabel { get; set; }
        public string CustomerLabel { get; set; }

        /// <summary>Kira gün sayısı (en az 1).</summary>
        public int TotalDays
        {
            get
            {
                int days = (EndDate.Date - StartDate.Date).Days;
                return days < 1 ? 1 : days;
            }
        }

        /// <summary>
        /// Verilen araç üzerinden polimorfik fiyat hesabını çalıştırıp TotalPrice'a yazar.
        /// </summary>
        public void ApplyPrice(Car car)
        {
            TotalPrice = car.CalculatePrice(TotalDays);
        }
    }
}
