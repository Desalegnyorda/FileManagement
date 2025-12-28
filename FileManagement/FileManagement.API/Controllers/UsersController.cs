using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using FileManagement.Core.Entities;
using FileManagement.Application.DTOs.Users;
using Microsoft.EntityFrameworkCore;
using FileManagement.Infrastructure.Persistence;

namespace FileManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AdminGroupPolicy")]
public class UsersController : ControllerBase
{
    private readonly UserManager<User> _userManager;
    private readonly ILogger<UsersController> _logger;
    private readonly AppDbContext _context;

    public UsersController(
        UserManager<User> userManager,
        ILogger<UsersController> logger,
        AppDbContext context)
    {
        _userManager = userManager;
        _logger = logger;
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto)
    {
        // Check if group exists
        var group = await _context.Groups
            .FirstOrDefaultAsync(g => g.Name == dto.Group);
            
        if (group == null)
        {
            return BadRequest($"Group '{dto.Group}' does not exist.");
        }

        // Check if user already exists
        var existingUser = await _userManager.FindByEmailAsync(dto.Email);
        if (existingUser != null)
        {
            return BadRequest("User with this email already exists.");
        }

        // Create new user
        var user = new User
        {
            UserName = dto.Username,
            Email = dto.Email,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }

        // Add user to group
        await _context.UserGroups.AddAsync(new UserGroup 
        { 
            UserId = user.Id, 
            GroupId = group.Id 
        });
        
        await _context.SaveChangesAsync();
        _logger.LogInformation($"User {user.Email} created in group {dto.Group}");
        
        return Ok(new { UserId = user.Id, Message = "User created successfully" });
    }

    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _userManager.Users
            .Include(u => u.UserGroups)
            .ThenInclude(ug => ug.Group)
            .Select(u => new UserDto
            {
                Id = u.Id,
                Username = u.UserName ?? string.Empty,
                Email = u.Email ?? string.Empty,
                FirstName = u.FirstName ?? string.Empty,
                LastName = u.LastName ?? string.Empty,
                Groups = u.UserGroups.Select(ug => ug.Group.Name).ToList()
            })
            .ToListAsync();

        return Ok(users);
    }
}
