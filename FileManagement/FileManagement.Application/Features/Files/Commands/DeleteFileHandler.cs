using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using FileManagement.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace FileManagement.Application.Features.Files.Commands
{
    public class DeleteFileHandler : IRequestHandler<DeleteFileCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteFileHandler> _logger;

        public DeleteFileHandler(IUnitOfWork unitOfWork, ILogger<DeleteFileHandler> logger)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<Unit> Handle(DeleteFileCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Attempting to delete file with ID: {FileId}", request.Id);

            try
            {
                var file = await _unitOfWork.Files.GetByIdAsync(request.Id);
                if (file == null)
                {
                    _logger.LogWarning("File with ID {FileId} not found", request.Id);
                    return Unit.Value;
                }

                await _unitOfWork.Files.DeleteAsync(file); // ✅ Updated to async version
                await _unitOfWork.CompleteAsync();

                _logger.LogInformation("Successfully deleted file with ID: {FileId}", request.Id);
                return Unit.Value;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting file with ID {FileId}: {ErrorMessage}",
                    request.Id, ex.Message);
                throw; // Re-throw to be handled by global exception handler
            }
        }
    }
}
