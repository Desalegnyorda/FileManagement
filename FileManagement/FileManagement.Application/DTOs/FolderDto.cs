using System;
using System.Collections.Generic;

namespace FileManagement.Application.DTOs
{
    public class FolderDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Path { get; set; }
        public string? Description { get; set; }
        public Guid? ParentId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        
        // Navigation properties
        public ICollection<FolderDto> SubFolders { get; set; } = new List<FolderDto>();
        public ICollection<FileDto> Files { get; set; } = new List<FileDto>();
    }
}
