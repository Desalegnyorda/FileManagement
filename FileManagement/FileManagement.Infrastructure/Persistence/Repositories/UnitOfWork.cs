using FileManagement.Core.Interfaces;
using FileManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace FileManagement.Infrastructure.Persistence.Repositories;

public class UnitOfWork : IUnitOfWork, IDisposable
{
    private readonly AppDbContext _context;
    private bool _disposed = false;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Folders = new FolderRepository(_context);
        Files = new FileRepository(_context);
    }

    public IFolderRepository Folders { get; }
    public IFileRepository Files { get; }

    public async Task<int> CompleteAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task<DbContext> GetDbContextAsync()
    {
        return await Task.FromResult((DbContext)_context);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                _context.Dispose();
            }
            _disposed = true;
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
