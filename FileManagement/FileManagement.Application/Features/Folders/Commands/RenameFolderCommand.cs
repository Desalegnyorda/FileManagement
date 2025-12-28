using FileManagement.Core.Entities;
using FileManagement.Core.Interfaces;
using MediatR;

namespace FileManagement.Application.Features.Folders.Commands
{
    public record RenameFolderCommand(Guid Id, string NewName) : IRequest<Folder>;

    public class RenameFolderCommandHandler : IRequestHandler<RenameFolderCommand, Folder>
    {
        private readonly IFolderRepository _folderRepository;

        public RenameFolderCommandHandler(IFolderRepository folderRepository)
        {
            _folderRepository = folderRepository;
        }

        public async Task<Folder> Handle(RenameFolderCommand request, CancellationToken cancellationToken)
        {
            var folder = await _folderRepository.GetByIdAsync(request.Id);
            if (folder == null)
                throw new DirectoryNotFoundException("Folder not found.");

            await _folderRepository.RenameFolderAsync(request.Id, request.NewName);
            return folder;
        }
    }
}
