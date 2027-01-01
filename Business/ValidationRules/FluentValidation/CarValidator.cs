using System.Linq;
using Entities.Concrete;
using FluentValidation;

namespace Business.ValidationRules.FluentValidation
{
    public class CarValidator : AbstractValidator<Car>
    {
        public CarValidator()
        {
            RuleFor(c => c.BrandId).NotEmpty();
            RuleFor(c => c.ColorId).NotEmpty();
            RuleFor(c => c.ModelName).NotEmpty().MaximumLength(50);
            RuleFor(c => c.Descriptions).NotEmpty().MinimumLength(2).MaximumLength(100);
            RuleFor(c => c.ModelYears).GreaterThan(1900);
            RuleFor(c => c.DailyPrice).GreaterThan(0);
            RuleFor(c => c.Segment).Must(Car.Segments.Contains).WithMessage("Geçersiz araç sınıfı.");
            RuleFor(c => c.Transmission).Must(Car.Transmissions.Contains).WithMessage("Geçersiz vites türü.");
            RuleFor(c => c.FuelType).Must(Car.FuelTypes.Contains).WithMessage("Geçersiz yakıt türü.");
            RuleFor(c => c.Seats).InclusiveBetween(1, 9);
            RuleFor(c => c.Luggage).InclusiveBetween(0, 10);
            RuleFor(c => c.Deposit).GreaterThanOrEqualTo(0);
            RuleFor(c => c.DailyKmLimit).GreaterThan(0);
            RuleFor(c => c.MinDriverAge).InclusiveBetween(18, 99);
            RuleFor(c => c.MinLicenseYears).InclusiveBetween(0, 50);
        }
    }
}
