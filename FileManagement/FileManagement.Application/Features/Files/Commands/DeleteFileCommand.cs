using MediatR;
using System;

namespace FileManagement.Application.Features.Files.Commands
{
    public record DeleteFileCommand(Guid Id) : IRequest;
}
