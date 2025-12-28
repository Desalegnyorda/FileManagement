using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using FileManagement.Application.DTOs;
using FileManagement.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FileManagement.Application.Features.Folders.Queries;

public class GetFolderTreeHandler : IRequestHandler<GetFolderTreeQuery, List<FolderDto>>
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<GetFolderTreeHandler> _logger;

    public GetFolderTreeHandler(IUnitOfWork uow, ILogger<GetFolderTreeHandler> logger)
    {
        _uow = uow ?? throw new ArgumentNullException(nameof(uow));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<List<FolderDto>> Handle(GetFolderTreeQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching folder tree with root ID: {RootId}", request.RootId?.ToString() ?? "null");

        try
        {
            // Load all folders
            var allFolders = await _uow.Folders.GetAllAsync();
            
            // Load all files
            var allFiles = await _uow.Files.GetAllAsync();
            
            // Group files by folder ID
            var filesByFolderId = allFiles.GroupBy(f => f.FolderId)
                .ToDictionary(g => g.Key, g => g.ToList());

            // Map folders to DTOs
            var dtoLookup = allFolders.ToDictionary(
                f => f.Id,
                f => new FolderDto
                {
                    Id = f.Id,
                    Name = f.Name,
                    Description = f.Description,
                    Path = f.Path,
                    ParentId = f.ParentFolderId,
                    CreatedAt = f.CreatedAt,
                    UpdatedAt = f.UpdatedAt,
                    Files = filesByFolderId.TryGetValue(f.Id, out var files) 
                        ? files.Select(fi => new FileDto
                        {
                            Id = fi.Id,
                            Name = fi.Name,
                            Path = fi.Path,
                            ContentType = fi.ContentType,
                            Extension = fi.FileExtension,
                            SizeInBytes = fi.SizeInBytes,
                            FolderId = fi.FolderId,
                            CreatedAt = fi.CreatedAt,
                            UpdatedAt = fi.UpdatedAt
                        }).ToList() 
                        : new List<FileDto>(),
                    SubFolders = new List<FolderDto>()
                });

            // Build the tree structure
            foreach (var folder in allFolders)
            {
                if (folder.ParentFolderId.HasValue && dtoLookup.TryGetValue(folder.ParentFolderId.Value, out var parentDto))
                {
                    if (dtoLookup.TryGetValue(folder.Id, out var childDto))
                    {
                        parentDto.SubFolders.Add(childDto);
                    }
                }
            }

            // Return root folders or the specified subtree
            if (request.RootId.HasValue)
            {
                return dtoLookup.TryGetValue(request.RootId.Value, out var rootDto) 
                    ? new List<FolderDto> { rootDto } 
                    : new List<FolderDto>();
            }

            return dtoLookup.Values
                .Where(fd => !fd.ParentId.HasValue)
                .ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while fetching folder tree: {ErrorMessage}", ex.Message);
            throw; // Re-throw to be handled by the global exception handler
        }
    }
}
