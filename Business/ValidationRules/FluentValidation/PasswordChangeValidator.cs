using Entities.DTOs;
using FluentValidation;

namespace Business.ValidationRules.FluentValidation
{
    public class PasswordChangeValidator : AbstractValidator<PasswordChangeDto>
    {
        public PasswordChangeValidator()
        {
            RuleFor(p => p.OldPassword).NotEmpty();
            RuleFor(p => p.NewPassword).NotEmpty().MinimumLength(8).MaximumLength(128);
        }
    }
}
