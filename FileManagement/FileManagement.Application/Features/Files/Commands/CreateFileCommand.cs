using FileManagement.Application.DTOs;
using MediatR;
using System;

namespace FileManagement.Application.Features.Files.Commands
{
    public record CreateFileCommand(
        string Name,
        string Path,
        string ContentType,
        string FileExtension,
        long SizeInBytes,
        Guid FolderId,
        string? Description // ✅ Added description
    ) : IRequest<FileDto>;
}
