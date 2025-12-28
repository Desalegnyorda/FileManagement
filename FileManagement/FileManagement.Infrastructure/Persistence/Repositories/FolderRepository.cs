using Microsoft.EntityFrameworkCore;
using FileManagement.Core.Entities;
using FileManagement.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace FileManagement.Infrastructure.Persistence.Repositories
{
    public class FolderRepository : IFolderRepository
    {
        private readonly AppDbContext _context;

        public FolderRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task AddAsync(Folder entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            await _context.Folders.AddAsync(entity);
        }

        public void Delete(Folder entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            _context.Folders.Remove(entity);
        }

        public async Task<IEnumerable<Folder>> GetAllAsync()
        {
            return await _context.Folders.ToListAsync();
        }

        public async Task<Folder?> GetByIdAsync(Guid id)
        {
            return await _context.Folders.FindAsync(id);
        }

        public async Task<IEnumerable<Folder>> GetSubFoldersAsync(Guid parentId)
        {
            return await _context.Folders
                .Where(f => f.ParentFolderId == parentId)
                .ToListAsync();
        }

        public async Task<Folder?> GetWithChildrenAsync(Guid id)
        {
            return await _context.Folders
                .Include(f => f.Files)
                .Include(f => f.SubFolders)
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        public void Update(Folder entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            _context.Entry(entity).State = EntityState.Modified;
        }

        // ✅ Rename folder in both filesystem and database
        public async Task RenameFolderAsync(Guid id, string newName)
        {
            var folder = await _context.Folders.FindAsync(id);
            if (folder != null)
            {
                folder.Name = newName;
                folder.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Folders
                .AnyAsync(f => f.Id == id, cancellationToken);
        }
    }
}
