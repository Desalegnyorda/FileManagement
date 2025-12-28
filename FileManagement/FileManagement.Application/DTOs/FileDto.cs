using System;

namespace FileManagement.Application.DTOs
{
    public class FileDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public string Extension { get; set; } = string.Empty;
        public long SizeInBytes { get; set; }
        public string? Description { get; set; } // ✅ Added description
        public Guid FolderId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
