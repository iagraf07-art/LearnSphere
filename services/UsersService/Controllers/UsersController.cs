using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UsersService.Data;
using UsersService.Models;

namespace UsersService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly UsersDbContext _db;
    private readonly ILogger<UsersController> _logger;

    public UsersController(UsersDbContext db, ILogger<UsersController> logger)
    {
        _db = db;
        _logger = logger;
    }

    public record RegisterUserRequest(string FullName, string Email, string? SkillLevel);

    [HttpGet("health")]
    public IActionResult Health() => Ok(new { status = "ok", service = "UsersService" });

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterUserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FullName) || string.IsNullOrWhiteSpace(request.Email))
            return BadRequest(new { message = "Имя и Email обязательны для регистрации." });

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var existingUser = await _db.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail);
        if (existingUser != null)
        {
            _logger.LogInformation("Пользователь {Email} уже существует (ID={Id})", normalizedEmail, existingUser.Id);
            return Ok(existingUser);
        }

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = normalizedEmail,
            SkillLevel = string.IsNullOrWhiteSpace(request.SkillLevel) ? "Новичок" : request.SkillLevel.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Зарегистрирован новый ученик: {FullName} ({Email}), ID={Id}", user.FullName, user.Email, user.Id);
        return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _db.Users.OrderBy(u => u.Id).ToListAsync();
        _logger.LogInformation("Запрошен список пользователей. Всего: {Count}", users.Count);
        return Ok(users);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null)
        {
            _logger.LogWarning("Пользователь с ID={Id} не найден", id);
            return NotFound(new { message = $"Пользователь с ID {id} не найден." });
        }

        _logger.LogInformation("Выдана информация о пользователе ID={Id} ({FullName})", user.Id, user.FullName);
        return Ok(user);
    }
}
