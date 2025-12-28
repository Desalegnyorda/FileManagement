using FileManagement.Core.Entities;

namespace FileManagement.Core.Interfaces
{
    public interface IFolderRepository : IRepository<Folder>
    {
        Task<IEnumerable<Folder>> GetSubFoldersAsync(Guid parentId);
        Task<Folder?> GetWithChildrenAsync(Guid id);
        Task RenameFolderAsync(Guid id, string newName);
        Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
