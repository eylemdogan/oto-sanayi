namespace vrCar.Models
{
    /// <summary>Truck — yük kapasitesine göre ek ücretli araç tipi.</summary>
    public class Truck : Car
    {
        // Ton cinsinden yük kapasitesi.
        public decimal CargoCapacity { get; set; } = 3m;

        private const decimal RateMultiplier = 1.5m;
        private const decimal CargoFeePerTonPerDay = 10m;

        public override CarType Type => CarType.Truck;

        // Truck: günlük ücret %50 zamlı + yük kapasitesi başına günlük ek ücret.
        public override decimal CalculatePrice(int days)
        {
            return (DailyRate * RateMultiplier * days) + (CargoCapacity * CargoFeePerTonPerDay * days);
        }
    }
}
