using Entities.Concrete;
using FluentValidation;

namespace Business.ValidationRules.FluentValidation
{
    public class OfficeValidator : AbstractValidator<Office>
    {
        public OfficeValidator()
        {
            RuleFor(o => o.Name).NotEmpty().MaximumLength(100);
            RuleFor(o => o.City).NotEmpty().MaximumLength(50);
            RuleFor(o => o.Address).NotEmpty().MaximumLength(250);
            RuleFor(o => o.Phone).MaximumLength(20);
            RuleFor(o => o.WorkingHours).NotEmpty().MaximumLength(100);
        }
    }
}
