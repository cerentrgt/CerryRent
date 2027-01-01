using System;
using System.Collections.Generic;
using Core.Entities;

namespace Entities.DTOs
{
    // Fiyat hesaplamak için yeterli bilgi.
    public class RentalQuoteRequestDto : IDto
    {
        public int CarId { get; set; }
        public int PickupOfficeId { get; set; }
        public int ReturnOfficeId { get; set; }
        public DateTime RentDate { get; set; }
        public DateTime ReturnDate { get; set; }
        public List<ExtraSelectionDto> Extras { get; set; } = new();
    }

    public class RentalRequestDto : RentalQuoteRequestDto
    {
        public string DriverName { get; set; }
        public string DriverPhone { get; set; }
        // Yaş ve ehliyet şartını kontrol etmek için kullanılır, saklanmaz.
        public DateOnly DriverBirthDate { get; set; }
        public DateOnly DriverLicenseDate { get; set; }
        public string CompanyName { get; set; }
    }

    public class ExtraSelectionDto : IDto
    {
        public int ExtraId { get; set; }
        public int Quantity { get; set; }
    }
}
