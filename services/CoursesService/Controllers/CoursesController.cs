using CoursesService.Data;
using CoursesService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoursesService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly CoursesDbContext _db;
    private readonly ILogger<CoursesController> _logger;

    public CoursesController(CoursesDbContext db, ILogger<CoursesController> logger)
    {
        _db = db;
        _logger = logger;
    }

    public record CreateCourseRequest(string Title, string? Slug, string? Description, string? Level, string? Category);

    [HttpGet("health")]
    public IActionResult Health() => Ok(new { status = "ok", service = "CoursesService" });

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var courses = await _db.Courses.Where(c => c.IsPublished).OrderBy(c => c.Id).ToListAsync();
        _logger.LogInformation("Выдан каталог курсов. Количество: {Count}", courses.Count);
        return Ok(courses);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var course = await _db.Courses.FindAsync(id);
        if (course == null)
        {
            _logger.LogWarning("Курс с ID={Id} не найден", id);
            return NotFound(new { message = $"Курс с ID {id} не найден." });
        }
        _logger.LogInformation("Выдана информация о курсе ID={Id}: {Title}", course.Id, course.Title);
        return Ok(course);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCourseRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            return BadRequest(new { message = "Название курса (Title) обязательно." });

        var slug = string.IsNullOrWhiteSpace(request.Slug)
            ? $"course-{Guid.NewGuid().ToString("N")[..8]}"
            : request.Slug.Trim().ToLowerInvariant();

        if (await _db.Courses.AnyAsync(c => c.Slug == slug))
            return Conflict(new { message = $"Курс со slug '{slug}' уже существует." });

        var course = new Course
        {
            Title = request.Title.Trim(),
            Slug = slug,
            Description = request.Description?.Trim() ?? string.Empty,
            Level = string.IsNullOrWhiteSpace(request.Level) ? "Начальный" : request.Level.Trim(),
            Category = string.IsNullOrWhiteSpace(request.Category) ? "Программирование" : request.Category.Trim(),
            IsPublished = true
        };

        _db.Courses.Add(course);
        await _db.SaveChangesAsync();
        _logger.LogInformation("Создан новый курс: {Title} (ID={Id})", course.Title, course.Id);
        return CreatedAtAction(nameof(GetById), new { id = course.Id }, course);
    }
}
