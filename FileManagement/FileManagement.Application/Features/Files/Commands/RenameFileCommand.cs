// File: FileManagement.Application/Features/Files/Commands/RenameFileCommand.cs
using FileManagement.Application.DTOs;
using MediatR;

namespace FileManagement.Application.Features.Files.Commands
{
    public record RenameFileCommand(Guid Id, string NewName) : IRequest<FileDto>;
}