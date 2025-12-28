using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FileManagement.Application.DTOs;
using FileManagement.Core.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace FileManagement.Application.Features.Files.Commands
{
    public class RenameFileCommandHandler : IRequestHandler<RenameFileCommand, FileDto>
    {
        private readonly IFileRepository _fileRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RenameFileCommandHandler> _logger;

        public RenameFileCommandHandler(
            IFileRepository fileRepository,
            IUnitOfWork unitOfWork,
            ILogger<RenameFileCommandHandler> logger)
        {
            _fileRepository = fileRepository ?? throw new ArgumentNullException(nameof(fileRepository));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<FileDto> Handle(RenameFileCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Renaming file with ID: {FileId} to {NewName}", request.Id, request.NewName);

            var file = await _fileRepository.GetByIdAsync(request.Id);
            if (file == null)
            {
                _logger.LogWarning("File not found with ID: {FileId}", request.Id);
                throw new FileNotFoundException($"File with ID {request.Id} not found.");
            }

            var directory = Path.GetDirectoryName(file.Path);
            var extension = Path.GetExtension(file.Path);
            var newPath = Path.Combine(directory!, $"{request.NewName}{extension}");

            if (File.Exists(file.Path))
            {
                _logger.LogDebug("Moving file from {OldPath} to {NewPath}", file.Path, newPath);
                File.Move(file.Path, newPath);
            }

            file.Name = request.NewName;
            file.Path = newPath;
            file.UpdatedAt = DateTime.UtcNow;

            await _fileRepository.UpdateAsync(file);
            await _unitOfWork.CompleteAsync();

            _logger.LogInformation("Successfully renamed file {FileId} to {NewName}", request.Id, request.NewName);

            return new FileDto
            {
                Id = file.Id,
                Name = file.Name,
                Path = file.Path,
                CreatedAt = file.CreatedAt,
                UpdatedAt = file.UpdatedAt
            };
        }
    }
}