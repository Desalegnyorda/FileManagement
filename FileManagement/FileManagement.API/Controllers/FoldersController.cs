using FileManagement.Application.DTOs;
using FileManagement.Application.Features.Folders.Commands;
using FileManagement.Application.Features.Folders.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FileManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // 🔐 All endpoints require login
    public class FoldersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public FoldersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // =========================
        // CREATE FOLDER (Admin, HR)
        // =========================
        [HttpPost]
        [Authorize(Roles = "Admin,HR")]
        public async Task<IActionResult> Create([FromBody] CreateFolderCommand command)
        {
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetTree), new { id = result.Id }, result);
        }

        // =========================
        // GET TREE (ALL ROLES)
        // =========================
        [HttpGet("tree")]
        public async Task<IActionResult> GetTree()
        {
            var result = await _mediator.Send(new GetFolderTreeQuery());
            return Ok(result);
        }

        // =========================
        // GET CONTENTS (ALL ROLES)
        // =========================
        [HttpGet("contents/{id}")]
        public async Task<IActionResult> GetFolderContents(Guid id)
        {
            var result = await _mediator.Send(new GetFolderContentsQuery(id));
            return result == null ? NotFound() : Ok(result);
        }

        // =========================
        // MOVE FOLDER (Admin, HR)
        // =========================
        [HttpPut("{id}/move")]
        [Authorize(Roles = "Admin,HR")]
        public async Task<IActionResult> Move(Guid id, [FromBody] MoveFolderCommand command)
        {
            if (id != command.FolderId)
                return BadRequest("Folder ID mismatch");

            var result = await _mediator.Send(command);
            return Ok(result);
        }

        // =========================
        // RENAME (Admin, HR)
        // =========================
        [HttpPut("{id}/rename")]
        [Authorize(Roles = "Admin,HR")]
        public async Task<IActionResult> Rename(Guid id, [FromBody] RenameRequestDto request)
        {
            if (id != request.Id)
                return BadRequest("Folder ID mismatch.");

            var command = new RenameFolderCommand(request.Id, request.NewName);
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
            await _mediator.Send(new DeleteFolderCommand(id));
            return NoContent();
        }
    }
}
