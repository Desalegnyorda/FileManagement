using System;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using FileManagement.Application.DTOs;
using FileManagement.Core.Entities;
using FileManagement.Core.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FileManagement.Application.Features.Folders.Queries
{
    public class GetFolderContentsQueryHandler : IRequestHandler<GetFolderContentsQuery, FolderContentsDto>
    {
        private readonly IFolderRepository _folderRepository;
        private readonly IFileRepository _fileRepository;

        public GetFolderContentsQueryHandler(IFolderRepository folderRepository, IFileRepository fileRepository)
        {
            _folderRepository = folderRepository ?? throw new ArgumentNullException(nameof(folderRepository));
            _fileRepository = fileRepository ?? throw new ArgumentNullException(nameof(fileRepository));
        }

        public async Task<FolderContentsDto> Handle(GetFolderContentsQuery request, CancellationToken cancellationToken)
        {
            var folder = await _folderRepository.GetByIdAsync(request.FolderId);
            if (folder == null)
            {
                return null;
            }

            var subfolders = await _folderRepository.GetSubFoldersAsync(request.FolderId);
            var files = await _fileRepository.GetByFolderIdAsync(request.FolderId);

            return new FolderContentsDto
            {
                Subfolders = subfolders?.Select(f => new FolderDto
                {
                    Id = f.Id,
                    Name = f.Name,
                    ParentId = f.ParentFolderId,
                    Path = f.Path,
                    CreatedAt = f.CreatedAt,
                    UpdatedAt = f.UpdatedAt
                }).ToList() ?? new List<FolderDto>(),
                Files = files?.Select(f => new FileDto
                {
                    Id = f.Id,
                    Name = f.Name,
                    SizeInBytes = f.SizeInBytes,
                    ContentType = f.ContentType,
                    FolderId = f.FolderId,
                    CreatedAt = f.CreatedAt,
                    UpdatedAt = f.UpdatedAt
                }).ToList() ?? new List<FileDto>()
            };
        }
    }
}
