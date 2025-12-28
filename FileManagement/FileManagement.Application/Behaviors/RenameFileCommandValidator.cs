// File: d:\FileManagement\FileManagement\FileManagement.Application\Validators\RenameFileCommandValidator.cs
using FluentValidation;
using FileManagement.Application.Features.Files.Commands;
using System.IO;
using System.Linq;

namespace FileManagement.Application.Behaviors
{
    public class RenameFileCommandValidator : AbstractValidator<RenameFileCommand>
    {
        public RenameFileCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("File ID is required.")
                .Must(id => id != Guid.Empty).WithMessage("File ID cannot be empty.");

            RuleFor(x => x.NewName)
                .NotEmpty().WithMessage("New file name is required.")
                .MaximumLength(255).WithMessage("File name cannot exceed 255 characters.")
                .Must(BeAValidFileName).WithMessage("File name contains invalid characters.");
        }

        private bool BeAValidFileName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            var invalidChars = Path.GetInvalidFileNameChars();
            return !name.Any(c => invalidChars.Contains(c));
        }
    }
}