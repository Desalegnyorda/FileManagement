// FileManagement.Application/Features/Files/Commands/MoveFileCommand.cs
using MediatR;
using FileManagement.Application.DTOs;

namespace FileManagement.Application.Features.Files.Commands
{
    public class MoveFileCommand : IRequest<FileDto>  // Changed from 'internal' to 'public'
    {
        public Guid FileId { get; }
        public Guid NewFolderId { get; }

        public MoveFileCommand(Guid fileId, Guid newFolderId)
        {
            FileId = fileId;
            NewFolderId = newFolderId;
        }
    }
}