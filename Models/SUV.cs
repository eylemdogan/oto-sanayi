namespace vrCar.Models
{
    /// <summary>SUV — sigorta ek ücretli araç tipi.</summary>
    public class SUV : Car
    {
        public bool HasFourWheelDrive { get; set; } = true;

        // Günlük zorunlu sigorta ücreti.
        private const decimal InsurancePerDay = 50m;
        private const decimal RateMultiplier = 1.25m;

        public override CarType Type => CarType.SUV;

        // SUV: günlük ücret %25 zamlı + günlük sigorta.
        public override decimal CalculatePrice(int days)
        {
            return (DailyRate * RateMultiplier * days) + (InsurancePerDay * days);
        }
    }
}
