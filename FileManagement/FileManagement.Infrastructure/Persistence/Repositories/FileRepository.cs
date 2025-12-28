using Azure.Core;
using FileManagement.Core.Entities;
using FileManagement.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace FileManagement.Infrastructure.Persistence.Repositories
{
    public class FileRepository : IFileRepository
    {
        private readonly AppDbContext _context;

        public FileRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<IEnumerable<FileEntity>> GetAllAsync()
        {
            return await _context.Files.ToListAsync();
        }

        public async Task<FileEntity?> GetByIdAsync(Guid id)
        {
            return await _context.Files.FindAsync(id);
        }

        public async Task<FileEntity?> GetByNameAsync(string name)
        {
            return await _context.Files.FirstOrDefaultAsync(f => f.Name == name);
        }

        public async Task<FileEntity> AddAsync(FileEntity entity)
        {
            await _context.Files.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task UpdateAsync(FileEntity entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(FileEntity entity)
        {
            _context.Files.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task MoveFileAsync(Guid fileId, Guid newFolderId)
        {
            var file = await _context.Files.FindAsync(fileId);
            if (file == null)
                throw new Exception("File not found.");

            file.FolderId = newFolderId;
            _context.Files.Update(file);
            await _context.SaveChangesAsync();
        }

        // ✅ Rename file in both database and file system
        public async Task RenameFileAsync(Guid id, string newName)
        {
            var file = await GetByIdAsync(id);
            if (file != null)
            {
                file.Name = newName;
                await UpdateAsync(file);
            }
        }

        public async Task<IEnumerable<FileEntity>> GetByFolderIdAsync(Guid folderId)
        {
            return await _context.Files
                .Where(f => f.FolderId == folderId)
                .ToListAsync();
        }
    }
}
