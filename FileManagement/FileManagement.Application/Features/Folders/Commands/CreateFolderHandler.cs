using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using FileManagement.Core.Entities;
using FileManagement.Core.Interfaces;
using FileManagement.Application.DTOs;
using Microsoft.Extensions.Logging;

namespace FileManagement.Application.Features.Folders.Commands
{
    public class CreateFolderHandler : IRequestHandler<CreateFolderCommand, FolderDto>
    {
        private readonly IUnitOfWork _uow;
        private readonly ILogger<CreateFolderHandler> _logger;

        public CreateFolderHandler(IUnitOfWork uow, ILogger<CreateFolderHandler> logger)
        {
            _uow = uow ?? throw new ArgumentNullException(nameof(uow));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<FolderDto> Handle(CreateFolderCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Creating new folder with name: {FolderName}", request.Name);

            try
            {
                var folder = new Folder
                {
                    Name = request.Name,
                    ParentFolderId = request.ParentFolderId,
                    Description = request.Description, // ✅ Added
                    CreatedAt = DateTime.UtcNow
                };

                await _uow.Folders.AddAsync(folder);
                await _uow.CompleteAsync();

                _logger.LogInformation("Successfully created folder with ID: {FolderId}", folder.Id);

                return new FolderDto
                {
                    Id = folder.Id,
                    Name = folder.Name,
                    Path = folder.Path,
                    Description = folder.Description,
                    ParentId = folder.ParentFolderId,
                    CreatedAt = folder.CreatedAt,
                    UpdatedAt = folder.UpdatedAt
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating folder: {ErrorMessage}", ex.Message);
                throw;
            }
        }
    }
}
