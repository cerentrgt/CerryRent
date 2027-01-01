using System;
using Core.Entities;

namespace Entities.Concrete
{
    public static class RentalStatus
    {
        public const string Active = "Active";
        public const string Cancelled = "Cancelled";
        public const string Completed = "Completed";
    }

    public class Rental : IEntity
    {
        public int Id { get; set; }
        // Müşterinin ofiste gösterdiği rezervasyon numarası.
        public string Code { get; set; }
        public string Status { get; set; } = RentalStatus.Active;
        public int CarId { get; set; }
        public int CustomerId { get; set; }
        public int? PickupOfficeId { get; set; }
        public int? ReturnOfficeId { get; set; }
        public DateTime RentDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal TotalPrice { get; set; }
        public string DriverName { get; set; }
        public string DriverPhone { get; set; }
    }
}
