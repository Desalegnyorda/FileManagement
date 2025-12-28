using FileManagement.Application.DTOs;
using FileManagement.Application.Features.Files.Commands;
using FileManagement.Application.Features.Files.Queries;
using FileManagement.Application.Features.Folders.Queries;
using FileManagement.Infrastructure.Security;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FileManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // 🔐 ALL endpoints require authentication
    public class FilesController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;
        private readonly IMediator _mediator;
        private readonly IConfiguration _config;
        private readonly FileEncryptor _fileEncryptor;

        public FilesController(
            IWebHostEnvironment env,
            IMediator mediator,
            IConfiguration config,
            FileEncryptor fileEncryptor)
        {
            _env = env;
            _mediator = mediator;
            _config = config;
            _fileEncryptor = fileEncryptor;
        }

        // =========================
        // UPLOAD (Admin, HR)
        // =========================
        [HttpPost("upload")]
        [Authorize(Roles = "Admin,HR")]
        [RequestSizeLimit(100_000_000)]
        public async Task<IActionResult> Upload(
            [FromForm] IFormFile file,
            [FromForm] Guid folderId,
            [FromForm] string? description)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File is required");

            if (folderId == Guid.Empty)
                return BadRequest("Valid folder ID is required");

            var folderExists = await _mediator.Send(new FolderExistsQuery(folderId));
            if (!folderExists)
                return BadRequest("Folder does not exist");

            var uploadsPath = Path.Combine(_env.ContentRootPath, "wwwroot", "uploads");
            Directory.CreateDirectory(uploadsPath);

            var uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
            var savePath = Path.Combine(uploadsPath, uniqueFileName);

            using var stream = file.OpenReadStream();
            using var ms = new MemoryStream();
            await stream.CopyToAsync(ms);

            var encrypted = _fileEncryptor.Encrypt(ms.ToArray());
            await System.IO.File.WriteAllBytesAsync(savePath, encrypted);

            var relativePath = Path.Combine("uploads", uniqueFileName).Replace("\\", "/");
            var extension = Path.GetExtension(file.FileName).TrimStart('.');

            var command = new CreateFileCommand(
                file.FileName,
                relativePath,
                file.ContentType,
                extension,
                file.Length,
                folderId,
                description
            );

            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetFile), new { id = result.Id }, result);
        }

        // =========================
        // GET METADATA (ALL ROLES)
        // =========================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetFile(Guid id)
        {
            var file = await _mediator.Send(new GetFileByIdQuery(id));
            return file == null ? NotFound() : Ok(file);
        }

        // =========================
        // DOWNLOAD (Admin, HR, Manager)
        // =========================
        [HttpGet("{id}/download")]
        [Authorize(Roles = "Admin,HR,Manager")]
        public async Task<IActionResult> Download(Guid id)
        {
            var file = await _mediator.Send(new GetFileByIdQuery(id));
            if (file == null)
                return NotFound();

            var filePath = Path.Combine(_env.ContentRootPath, "wwwroot", file.Path.Replace('/', Path.DirectorySeparatorChar));
            if (!System.IO.File.Exists(filePath))
                return NotFound();

            var encrypted = await System.IO.File.ReadAllBytesAsync(filePath);
            var decrypted = _fileEncryptor.Decrypt(encrypted);

            return File(decrypted, file.ContentType, file.Name);
        }

        // =========================
        // OPEN (INLINE) (ALL ROLES)
        // =========================
        [HttpGet("{id}/open")]
        public async Task<IActionResult> Open(Guid id)
        {
            var file = await _mediator.Send(new GetFileByIdQuery(id));
            if (file == null)
                return NotFound();

            var filePath = Path.Combine(_env.ContentRootPath, "wwwroot", file.Path.Replace('/', Path.DirectorySeparatorChar));
            if (!System.IO.File.Exists(filePath))
                return NotFound();

            var encrypted = await System.IO.File.ReadAllBytesAsync(filePath);
            var decrypted = _fileEncryptor.Decrypt(encrypted);

            Response.Headers.Add("Content-Disposition", $"inline; filename=\"{file.Name}\"");
            Response.Headers.Add("X-Content-Type-Options", "nosniff");

            return File(decrypted, file.ContentType);
        }

        // =========================
        // MOVE (Admin, HR)
        // =========================
        [HttpPut("{id}/move")]
        [Authorize(Roles = "Admin,HR")]
        public async Task<IActionResult> Move(Guid id, [FromBody] MoveFileCommand command)
        {
            if (id != command.FileId)
                return BadRequest("File ID mismatch.");

            var result = await _mediator.Send(command);
            return Ok(result);
        }

        // =========================
        // DELETE (Admin ONLY)
        // =========================
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _mediator.Send(new DeleteFileCommand(id));
            return NoContent();
        }
    }
}
