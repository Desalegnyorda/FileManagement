// FileManagement.Core/Interfaces/IFileRepository.cs
using System.Collections.Generic;
using System.Threading.Tasks;
using FileManagement.Core.Entities;

namespace FileManagement.Core.Interfaces
{
    public interface IFileRepository
    {
        Task<IEnumerable<FileEntity>> GetAllAsync();
        Task<FileEntity?> GetByIdAsync(Guid id); // ✅ allow nullable
        Task<FileEntity?> GetByNameAsync(string name);
        Task<FileEntity> AddAsync(FileEntity entity);
        Task UpdateAsync(FileEntity entity);
        Task DeleteAsync(FileEntity entity);
        Task RenameFileAsync(Guid id, string newName);
        Task<IEnumerable<FileEntity>> GetByFolderIdAsync(Guid folderId);

    }

}