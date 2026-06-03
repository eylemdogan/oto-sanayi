using System;

namespace vrCar.Models
{
    /// <summary>Ödeme kaydı (simülasyon).</summary>
    public class Payment
    {
        public int Id { get; set; }
        public int ReservationId { get; set; }
        public decimal Amount { get; set; }
        public PaymentMethod Method { get; set; }
        public PaymentStatus Status { get; set; } = PaymentStatus.Paid;
        public DateTime PaidAt { get; set; }

        // Listelemede kolaylık için.
        public string ReservationLabel { get; set; }
    }
}
