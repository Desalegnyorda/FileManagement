using System;
using System.Collections.Generic;

namespace FileManagement.Core.Entities
{
    public class Folder : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
        public string? Description { get; set; } // ✅ Added description

        // Nullable Parent Folder ID (for subfolders)
        public Guid? ParentFolderId { get; set; }

        // Navigation properties
        public Folder? ParentFolder { get; set; }
        public ICollection<Folder> SubFolders { get; set; } = new List<Folder>();
        public ICollection<FileEntity> Files { get; set; } = new List<FileEntity>();
    }
}
