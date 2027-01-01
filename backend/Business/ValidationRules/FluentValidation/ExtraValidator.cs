using Entities.Concrete;
using FluentValidation;

namespace Business.ValidationRules.FluentValidation
{
    public class ExtraValidator : AbstractValidator<Extra>
    {
        public ExtraValidator()
        {
            RuleFor(e => e.Name).NotEmpty().MaximumLength(50);
            RuleFor(e => e.Description).MaximumLength(200);
            RuleFor(e => e.Price).GreaterThan(0);
            RuleFor(e => e.MaxQuantity).InclusiveBetween(1, 10);
        }
    }
}
