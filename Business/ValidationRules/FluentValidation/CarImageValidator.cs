using Core.Utilities.FileOperations;
using Entities.DTOs;
using FluentValidation;

namespace Business.ValidationRules.FluentValidation
{
    public class CarImageValidator : AbstractValidator<CarImagesDto>
    {
        private const int MaxFileSize = 3 * 1024 * 1024;

        public CarImageValidator()
        {
            RuleFor(x => x.ImageFile).Cascade(CascadeMode.Stop)
                .NotNull()
                .Must(file => file.Length <= MaxFileSize)
                    .WithMessage("Dosya boyutu en fazla 3MB olmalıdır.")
                .Must(file => ImageFormat.DetectExtension(file) != null)
                    .WithMessage("Dosya türü desteklenmiyor! Sadece JPEG ve PNG yüklenebilir.");
        }
    }
}
