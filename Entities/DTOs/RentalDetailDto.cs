using System;
using System.Collections.Generic;
using Core.Entities;

namespace Entities.DTOs
{
    public class RentalDetailDto : IDto
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Status { get; set; }
        public int CarId { get; set; }
        public string BrandName { get; set; }
        public string ModelName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string CompanyName { get; set; }
        public string DriverName { get; set; }
        public string DriverPhone { get; set; }
        public string PickupOffice { get; set; }
        public string ReturnOffice { get; set; }
        public DateTime RentDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal TotalPrice { get; set; }
        public bool CanCancel { get; set; }
        public List<RentalExtraDto> Extras { get; set; }
    }

    public class RentalExtraDto : IDto
    {
        public string Name { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
