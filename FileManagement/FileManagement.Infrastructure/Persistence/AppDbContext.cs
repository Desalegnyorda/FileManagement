using FileManagement.Core.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;

namespace FileManagement.Infrastructure.Persistence
{
    public class AppDbContext 
        : IdentityDbContext<User, IdentityRole<Guid>, Guid>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // ----------------------------
        // 📂 File Management Tables
        // ----------------------------
        public DbSet<Folder> Folders { get; set; }
        public DbSet<FileEntity> Files { get; set; }
        public DbSet<Group> Groups { get; set; } = null!;
        public DbSet<UserGroup> UserGroups { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ⚠️ REQUIRED for Identity
            base.OnModelCreating(modelBuilder);

            // ----------------------------
            // 🗂️ Folder Configuration
            // ----------------------------
            modelBuilder.Entity<Folder>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Name)
                      .IsRequired()
                      .HasMaxLength(255);

                entity.Property(e => e.Description)
                      .HasMaxLength(1000);

                entity.HasMany(e => e.SubFolders)
                      .WithOne(e => e.ParentFolder)
                      .HasForeignKey(e => e.ParentFolderId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(e => e.Files)
                      .WithOne(f => f.Folder)
                      .HasForeignKey(f => f.FolderId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ----------------------------
            // 📄 File Configuration
            // ----------------------------
            modelBuilder.Entity<FileEntity>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Name)
                      .IsRequired()
                      .HasMaxLength(255);

                entity.Property(e => e.Path)
                      .IsRequired();

                entity.Property(e => e.ContentType)
                      .IsRequired();

                entity.Property(e => e.FileExtension)
                      .IsRequired();

                entity.Property(e => e.SizeInBytes)
                      .IsRequired();

                entity.Property(e => e.Description)
                      .HasMaxLength(1000);
            });

            // ----------------------------
            // 👥 Group and UserGroup Configuration
            // ----------------------------
            modelBuilder.Entity<Group>(entity =>
            {
                entity.HasKey(g => g.Id);
                entity.Property(g => g.Name).IsRequired().HasMaxLength(100);
                entity.HasIndex(g => g.Name).IsUnique();
            });

            modelBuilder.Entity<UserGroup>(entity =>
            {
                entity.HasKey(ug => new { ug.UserId, ug.GroupId });

                entity.HasOne(ug => ug.User)
                    .WithMany(u => u.UserGroups)
                    .HasForeignKey(ug => ug.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ug => ug.Group)
                    .WithMany(g => g.UserGroups)
                    .HasForeignKey(ug => ug.GroupId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
