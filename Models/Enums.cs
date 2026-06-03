namespace vrCar.Models
{
    // Araç durumu
    public enum CarStatus
    {
        Available,   // Müsait
        Rented,      // Kirada
        Maintenance  // Bakımda
    }

    // Araç tipi (DB discriminator olarak da kullanılır)
    public enum CarType
    {
        Sedan,
        SUV,
        Truck
    }

    // Ödeme yöntemi
    public enum PaymentMethod
    {
        Cash,        // Nakit
        CreditCard   // Kredi Kartı
    }

    // Ödeme durumu
    public enum PaymentStatus
    {
        Pending,     // Beklemede
        Paid         // Ödendi
    }

    // Rezervasyon durumu
    public enum ReservationStatus
    {
        Active,      // Aktif (araç kirada)
        Completed,   // Tamamlandı (ödendi/iade)
        Cancelled    // İptal
    }
}
