using MediatR;

namespace FileManagement.Application.Features.Folders.Queries
{
    public class FolderExistsQuery : IRequest<bool>
    {
        public Guid FolderId { get; }

        public FolderExistsQuery(Guid folderId)
        {
            FolderId = folderId;
        }
    }
}
