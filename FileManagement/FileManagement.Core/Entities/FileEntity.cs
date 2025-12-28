using System;

namespace FileManagement.Core.Entities
{
    public class FileEntity : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public string FileExtension { get; set; } = string.Empty;
        public long SizeInBytes { get; set; }
        public string? Description { get; set; } // ✅ Added description
        public Guid FolderId { get; set; }

        // Navigation property
        public virtual Folder? Folder { get; set; }

        // Helper method to get the full file path
        public string GetFullPath()
        {
            return System.IO.Path.Combine(Path, $"{Name}{FileExtension}");
        }
    }
}
