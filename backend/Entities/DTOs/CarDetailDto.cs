using Core.Entities;

namespace Entities.DTOs
{
    public class CarDetailDto : IDto
    {
        public int Id { get; set; }
        public int ColorId { get; set; }
        public int BrandId { get; set; }
        public string BrandName { get; set; }
        public string ModelName { get; set; }
        public string ColorName { get; set; }
        public decimal DailyPrice { get; set; }
        public string Descriptions { get; set; }
        public int ModelYears { get; set; }
        public string Segment { get; set; }
        public string Transmission { get; set; }
        public string FuelType { get; set; }
        public int Seats { get; set; }
        public int Luggage { get; set; }
        public decimal Deposit { get; set; }
        public int DailyKmLimit { get; set; }
        public int MinDriverAge { get; set; }
        public int MinLicenseYears { get; set; }
        // Aracın ilk resmi, yoksa null.
        public string ImagePath { get; set; }
    }
}
