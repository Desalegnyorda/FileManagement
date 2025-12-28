using FluentValidation;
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
