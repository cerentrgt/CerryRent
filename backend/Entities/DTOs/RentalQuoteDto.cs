using Core.Entities;

namespace Entities.DTOs
{
    public class RentalQuoteDto : IDto
    {
        public bool IsAvailable { get; set; }
        public int Days { get; set; }
        public decimal CarTotal { get; set; }
        public decimal ExtrasTotal { get; set; }
        public decimal OneWayFee { get; set; }
        public decimal Total { get; set; }
        public decimal Deposit { get; set; }
    }
}
