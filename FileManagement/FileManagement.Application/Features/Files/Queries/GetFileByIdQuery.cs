using System;
using System.Collections.Generic;
using FileManagement.Application.DTOs;
using FileManagement.Core.Entities;
using FileManagement.Core.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace FileManagement.Application.Features.Files.Queries
{
    public record GetFileByIdQuery(Guid Id) : IRequest<FileDto>;

    public class GetFileByIdQueryHandler : IRequestHandler<GetFileByIdQuery, FileDto>
    {
        private readonly IFileRepository _repository;
        private readonly ILogger<GetFileByIdQueryHandler> _logger;

        public GetFileByIdQueryHandler(IFileRepository repository, ILogger<GetFileByIdQueryHandler> logger)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<FileDto> Handle(GetFileByIdQuery request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Fetching file with ID: {FileId}", request.Id);
            
            try
            {
                var file = await _repository.GetByIdAsync(request.Id);

                if (file == null)
                {
                    _logger.LogWarning("File with ID {FileId} not found", request.Id);
                    throw new KeyNotFoundException($"File with ID {request.Id} not found.");
                }

                _logger.LogInformation("Successfully retrieved file with ID: {FileId}", request.Id);

                return new FileDto
                {
                    Id = file.Id,
                    Name = file.Name,
                    Path = file.Path,
                    ContentType = file.ContentType,
                    Extension = file.FileExtension,
                    SizeInBytes = file.SizeInBytes,
                    FolderId = file.FolderId,
                    CreatedAt = file.CreatedAt,
                    UpdatedAt = file.UpdatedAt
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching file with ID {FileId}: {ErrorMessage}", 
                    request.Id, ex.Message);
                throw; // Re-throw to be handled by the global exception handler
            }
        }
    }
}
