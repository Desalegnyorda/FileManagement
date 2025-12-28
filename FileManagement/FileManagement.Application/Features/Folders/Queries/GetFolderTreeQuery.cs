using MediatR;
using System;
using FileManagement.Application.DTOs;

namespace FileManagement.Application.Features.Folders.Queries;

public record GetFolderTreeQuery(Guid? RootId = null) : IRequest<List<FolderDto>>;
