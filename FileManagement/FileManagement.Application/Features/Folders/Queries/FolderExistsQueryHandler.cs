using FileManagement.Core.Interfaces;
using MediatR;

namespace FileManagement.Application.Features.Folders.Queries
{
    public class FolderExistsQueryHandler : IRequestHandler<FolderExistsQuery, bool>
    {
        private readonly IFolderRepository _folderRepository;

        public FolderExistsQueryHandler(IFolderRepository folderRepository)
        {
            _folderRepository = folderRepository;
        }

        public async Task<bool> Handle(FolderExistsQuery request, CancellationToken cancellationToken)
        {
            return await _folderRepository.ExistsAsync(request.FolderId, cancellationToken);
        }
    }
}
