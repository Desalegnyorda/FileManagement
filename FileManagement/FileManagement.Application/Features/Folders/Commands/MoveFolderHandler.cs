using MediatR;
using FileManagement.Core.Interfaces;

namespace FileManagement.Application.Features.Folders.Commands;

public class MoveFolderHandler : IRequestHandler<MoveFolderCommand>
{
    private readonly IUnitOfWork _uow;
    public MoveFolderHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<Unit> Handle(MoveFolderCommand request, CancellationToken cancellationToken)
    {
        var folder = await _uow.Folders.GetByIdAsync(request.FolderId);
        if (folder == null) throw new KeyNotFoundException("Folder not found");

        // Prevent moving into itself or its descendant - naive check: don't allow NewParentId == folderId
        if (request.NewParentId == folder.Id) throw new InvalidOperationException("Cannot move folder into itself");

        folder.ParentFolderId = request.NewParentId;
        _uow.Folders.Update(folder);
        await _uow.CompleteAsync();
        return Unit.Value;
    }
}
