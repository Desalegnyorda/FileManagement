using FluentValidation;
using FileManagement.Application.Features.Files.Commands;
using FileManagement.Application.Features.Folders.Commands;
using FileManagement.Core.Interfaces;

namespace FileManagement.Application.Validators;

public class CreateFolderCommandValidator : AbstractValidator<CreateFolderCommand>
{
    public CreateFolderCommandValidator(IUnitOfWork uow)
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(255);

        RuleFor(x => x.ParentId).MustAsync(async (parentId, ct) =>
        {
            if (!parentId.HasValue) return true;
            return await uow.Folders.GetByIdAsync(parentId.Value) != null;
        }).WithMessage("Parent folder does not exist");
    }
}

public class CreateFileCommandValidator : AbstractValidator<CreateFileCommand>
{
    public CreateFileCommandValidator(IUnitOfWork uow)
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(255);
        RuleFor(x => x.Path).NotEmpty();
        RuleFor(x => x.ContentType).NotEmpty();
        RuleFor(x => x.FileExtension).NotEmpty();
        RuleFor(x => x.SizeInBytes).GreaterThan(0);
        
        RuleFor(x => x.FolderId)
            .NotEmpty()
            .MustAsync(async (folderId, ct) => 
                await uow.Folders.GetByIdAsync(folderId) != null)
            .WithMessage("Specified folder does not exist");
    }
}
