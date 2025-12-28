using MediatR;
using FileManagement.Application.DTOs;
using System;

namespace FileManagement.Application.Features.Folders.Commands
{
    public record CreateFolderCommand(
        string Name,
        Guid? ParentFolderId, // ✅ updated property name
        string? Description // ✅ Added description
    ) : IRequest<FolderDto>;
}
