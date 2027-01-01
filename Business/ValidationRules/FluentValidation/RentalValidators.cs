using System;
using System.Linq;
using Entities.DTOs;
using FluentValidation;

namespace Business.ValidationRules.FluentValidation
{
    public class RentalQuoteRequestValidator : AbstractValidator<RentalQuoteRequestDto>
    {
        public RentalQuoteRequestValidator()
        {
            RuleFor(r => r.CarId).NotEmpty();
            RuleFor(r => r.PickupOfficeId).NotEmpty();
            RuleFor(r => r.ReturnOfficeId).NotEmpty();
            RuleFor(r => r.RentDate).Must(date => date >= DateTime.Now).WithMessage("Alış zamanı geçmişte olamaz.");
            RuleFor(r => r.ReturnDate).GreaterThan(r => r.RentDate).WithMessage("İade, alış zamanından sonra olmalı.");
            RuleFor(r => r.ReturnDate).Must((r, date) => date <= r.RentDate.AddDays(90))
                .WithMessage("En fazla 90 günlük kiralama yapılabilir.");
            RuleFor(r => r.Extras).NotNull()
                .Must(extras => extras == null || extras.Select(e => e.ExtraId).Distinct().Count() == extras.Count)
                .WithMessage("Aynı ek hizmet iki kez seçilemez.");
        }
    }

    public class RentalRequestValidator : AbstractValidator<RentalRequestDto>
    {
        public RentalRequestValidator()
        {
            Include(new RentalQuoteRequestValidator());
            RuleFor(r => r.DriverName).NotEmpty().MaximumLength(100);
            RuleFor(r => r.DriverPhone).NotEmpty().Matches(@"^\+?[0-9 ()]{10,20}$").WithMessage("Geçerli bir telefon numarası girin.");
            RuleFor(r => r.DriverBirthDate).NotEmpty();
            RuleFor(r => r.DriverLicenseDate).NotEmpty().GreaterThan(r => r.DriverBirthDate)
                .WithMessage("Ehliyet tarihi doğum tarihinden sonra olmalı.");
            RuleFor(r => r.CompanyName).MaximumLength(100);
        }
    }
}
