using Core.Entities;

namespace Entities.Concrete
{
    public class Car : IEntity
    {
        public static readonly string[] Segments = { "Ekonomik", "Orta", "SUV", "Üst" };
        public static readonly string[] Transmissions = { "Manuel", "Otomatik" };
        public static readonly string[] FuelTypes = { "Benzin", "Dizel", "Hibrit", "Elektrik" };

        public int Id { get; set; }
        public int ColorId { get; set; }
        public int BrandId { get; set; }
        public string ModelName { get; set; }
        public string Descriptions { get; set; }
        public decimal DailyPrice { get; set; }
        public int ModelYears { get; set; }
        public string Segment { get; set; }
        public string Transmission { get; set; }
        public string FuelType { get; set; }
        public int Seats { get; set; }
        public int Luggage { get; set; }

        // Kiralama koşulları
        public decimal Deposit { get; set; }
        public int DailyKmLimit { get; set; }
        public int MinDriverAge { get; set; }
        public int MinLicenseYears { get; set; }
    }
}
