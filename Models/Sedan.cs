namespace vrCar.Models
{
    /// <summary>Sedan — temel araç. Kalıtım + polimorfizm örneği.</summary>
    public class Sedan : Car
    {
        public int SeatCount { get; set; } = 5;

        public override CarType Type => CarType.Sedan;

        // En sade fiyatlandırma: sadece günlük ücret x gün.
        public override decimal CalculatePrice(int days)
        {
            return DailyRate * days;
        }
    }
}
