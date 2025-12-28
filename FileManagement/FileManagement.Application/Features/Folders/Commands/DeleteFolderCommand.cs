using MediatR;
using System;

namespace FileManagement.Application.Features.Folders.Commands;

public record DeleteFolderCommand(Guid FolderId) : IRequest;
