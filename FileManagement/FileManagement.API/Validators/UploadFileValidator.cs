using FluentValidation;
using Microsoft.AspNetCore.Http;
using System;

namespace FileManagement.API.Validators
{
    public class UploadFileValidator : AbstractValidator<(IFormFile File, Guid FolderId)>
    {
        public UploadFileValidator()
        {
            RuleFor(x => x.File)
                .NotNull().WithMessage("File is required")
                .Must(file => file.Length > 0).WithMessage("File is empty");

            RuleFor(x => x.FolderId)
                .NotEmpty().WithMessage("Folder ID is required");
        }
    }
}
