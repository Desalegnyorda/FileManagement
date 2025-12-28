using MediatR;
using FileManagement.Application.DTOs;

namespace FileManagement.Application.Features.Folders.Queries
{
    public record GetFolderContentsQuery(Guid FolderId) : IRequest<FolderContentsDto>;
}
