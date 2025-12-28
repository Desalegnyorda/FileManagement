using MediatR;
using Microsoft.EntityFrameworkCore;
using FileManagement.Core.Interfaces;
using FileManagement.Core.Entities;

namespace FileManagement.Application.Features.Folders.Commands;

public class DeleteFolderHandler : IRequestHandler<DeleteFolderCommand>
{
    private readonly IUnitOfWork _uow;
    public DeleteFolderHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<Unit> Handle(DeleteFolderCommand request, CancellationToken cancellationToken)
    {
        // Load folder with children recursively using EF via explicit loading approach
        var folder = await _uow.Folders.GetWithChildrenAsync(request.FolderId);
        if (folder == null) throw new KeyNotFoundException("Folder not found");

        // Because we configured cascade delete in DbContext, removing the folder will remove all descendants & files.
        _uow.Folders.Delete(folder);
        await _uow.CompleteAsync();

        return Unit.Value;
    }
}
