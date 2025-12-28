using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using FileManagement.Core.Entities;
using FileManagement.Core.Interfaces;
using FileManagement.Application.DTOs;
using Microsoft.Extensions.Logging;

namespace FileManagement.Application.Features.Files.Commands
{
    public class CreateFileHandler : IRequestHandler<CreateFileCommand, FileDto>
    {
        private readonly IUnitOfWork _uow;
        private readonly ILogger<CreateFileHandler> _logger;

        public CreateFileHandler(IUnitOfWork uow, ILogger<CreateFileHandler> logger)
        {
            _uow = uow ?? throw new ArgumentNullException(nameof(uow));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<FileDto> Handle(CreateFileCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Creating new file with name: {FileName}", request.Name);

            try
            {
                var file = new FileEntity
                {
                    Name = request.Name,
                    Path = request.Path,
                    ContentType = request.ContentType,
                    FileExtension = request.FileExtension,
                    SizeInBytes = request.SizeInBytes,
                    FolderId = request.FolderId,
                    Description = request.Description, // ✅ Added
                    CreatedAt = DateTime.UtcNow
                };

                await _uow.Files.AddAsync(file);
                await _uow.CompleteAsync();

                _logger.LogInformation("Successfully created file with ID: {FileId}", file.Id);

                return new FileDto
                {
                    Id = file.Id,
                    Name = file.Name,
                    Path = file.Path,
                    ContentType = file.ContentType,
                    Extension = file.FileExtension,
                    SizeInBytes = file.SizeInBytes,
                    FolderId = file.FolderId,
                    Description = file.Description, // ✅ Added
                    CreatedAt = file.CreatedAt,
                    UpdatedAt = file.UpdatedAt
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating file: {ErrorMessage}", ex.Message);
                throw;
            }
        }
    }
}
