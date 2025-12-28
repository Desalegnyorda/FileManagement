using MediatR;
using System;

namespace FileManagement.Application.Features.Folders.Commands;

public record MoveFolderCommand(Guid FolderId, Guid? NewParentId) : IRequest;
