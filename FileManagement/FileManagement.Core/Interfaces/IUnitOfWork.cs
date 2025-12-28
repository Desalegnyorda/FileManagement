using System.Threading.Tasks;
using FileManagement.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace FileManagement.Core.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IFolderRepository Folders { get; }
    IFileRepository Files { get; }
    Task<int> CompleteAsync();
    Task<DbContext> GetDbContextAsync();
}
