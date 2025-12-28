using FileManagement.Core.Interfaces;
using FileManagement.Core.Settings;
using FileManagement.Infrastructure.Persistence;
using FileManagement.Infrastructure.Persistence.Repositories;
using FileManagement.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FileManagement.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Register DbContext
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    b => b.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)));

            // Register repositories and unit of work
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IFileRepository, FileRepository>();
            services.AddScoped<IFolderRepository, FolderRepository>();

            // ✅ Register strongly typed settings (correct fix)
            services.Configure<SecuritySettings>(options =>
                configuration.GetSection("SecuritySettings").Bind(options));

            // Register FileEncryptor for encryption/decryption
            services.AddScoped<FileEncryptor>();

            return services;
        }
    }
}
