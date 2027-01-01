using Entities.Concrete;
using FluentValidation;

namespace Business.ValidationRules.FluentValidation
{
    public class ContactMessageValidator : AbstractValidator<ContactMessage>
    {
        public ContactMessageValidator()
        {
            RuleFor(m => m.Name).NotEmpty().MaximumLength(100);
            RuleFor(m => m.Email).NotEmpty().EmailAddress().MaximumLength(256);
            RuleFor(m => m.Message).NotEmpty().MaximumLength(2000);
        }
    }
}
