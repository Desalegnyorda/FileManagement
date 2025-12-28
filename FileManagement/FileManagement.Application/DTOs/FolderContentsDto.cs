using System.Collections.Generic;

namespace FileManagement.Application.DTOs
{
    public class FolderContentsDto
    {
        public List<FolderDto> Subfolders { get; set; } = new();
        public List<FileDto> Files { get; set; } = new();
    }
}
