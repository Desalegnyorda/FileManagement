// FileManagement.Application/Features/Files/Commands/MoveFileHandler.cs
using MediatR;
using FileManagement.Core.Interfaces;  // Changed from FileManagement.Core.Repositories
using FileManagement.Application.DTOs;
using AutoMapper;
using FileManagement.Core.Entities;

namespace FileManagement.Application.Features.Files.Commands
{
    public class MoveFileHandler : IRequestHandler<MoveFileCommand, FileDto>
    {
        private readonly IFileRepository _fileRepository;
        private readonly IFolderRepository _folderRepository;
        private readonly IMapper _mapper;

        public MoveFileHandler(
            IFileRepository fileRepository,
            IFolderRepository folderRepository,
            IMapper mapper)
        {
            _fileRepository = fileRepository;
            _folderRepository = folderRepository;
            _mapper = mapper;
        }

        public async Task<FileDto> Handle(MoveFileCommand request, CancellationToken cancellationToken)
        {
            var file = await _fileRepository.GetByIdAsync(request.FileId);
            if (file == null)
                throw new FileNotFoundException($"File with ID {request.FileId} not found.");

            var targetFolder = await _folderRepository.GetByIdAsync(request.NewFolderId);
            if (targetFolder == null)
                throw new DirectoryNotFoundException($"Target folder with ID {request.NewFolderId} not found.");

            file.FolderId = request.NewFolderId;
            await _fileRepository.UpdateAsync(file);

            return _mapper.Map<FileDto>(file);
        }
    }
}