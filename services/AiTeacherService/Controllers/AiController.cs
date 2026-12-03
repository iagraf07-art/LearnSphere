using System.Net.Http.Json;
using AiTeacherService.Data;
using AiTeacherService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AiTeacherService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AiController : ControllerBase
{
    private readonly AiDbContext _db;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<AiController> _logger;

    public AiController(AiDbContext db, IHttpClientFactory httpClientFactory, ILogger<AiController> logger)
    {
        _db = db;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public record ChatRequest(int UserId, int? CourseId, string Message);
    private record UserDto(int Id, string FullName, string Email, string SkillLevel);
    private record CourseDto(int Id, string Title, string Description, string Level, string Category);

    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new { status = "ok", service = "AiTeacherService" });
    }

    [HttpPost("chat")]
    public async Task<IActionResult> Chat([FromBody] ChatRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest(new { message = "Сообщение не может быть пустым." });
        }

        // 1. HTTP-запрос в UsersService для проверки ученика
        var usersClient = _httpClientFactory.CreateClient("UsersService");
        UserDto? user;
        try
        {
            var userResponse = await usersClient.GetAsync($"/api/users/{request.UserId}");
            if (!userResponse.IsSuccessStatusCode)
            {
                _logger.LogWarning("UsersService вернул статус {StatusCode} для UserId={UserId}", userResponse.StatusCode, request.UserId);
                return NotFound(new { message = $"Ученик с ID {request.UserId} не найден в UsersService. Сначала зарегистрируйтесь." });
            }
            user = await userResponse.Content.ReadFromJsonAsync<UserDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка HTTP-связи с UsersService");
            return StatusCode(503, new { message = "Сервис пользователей (UsersService) временно недоступен." });
        }

        // 2. HTTP-запрос в CoursesService для получения контекста курса (если указан CourseId)
        CourseDto? course = null;
        if (request.CourseId.HasValue && request.CourseId.Value > 0)
        {
            var coursesClient = _httpClientFactory.CreateClient("CoursesService");
            try
            {
                var courseResponse = await coursesClient.GetAsync($"/api/courses/{request.CourseId.Value}");
                if (courseResponse.IsSuccessStatusCode)
                {
                    course = await courseResponse.Content.ReadFromJsonAsync<CourseDto>();
                    _logger.LogInformation("Получен контекст курса от CoursesService: {CourseTitle}", course?.Title);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Не удалось получить курс ID={CourseId} от CoursesService, отвечаем без привязки к курсу.", request.CourseId.Value);
            }
        }

        // 3. Генерация ответа AI-преподавателя с учетом профиля ученика и курса
        var studentName = user?.FullName ?? "Ученик";
        var skillLevel = user?.SkillLevel ?? "Новичок";
        var reply = GenerateTeacherReply(studentName, skillLevel, course, request.Message);

        // 4. Сохранение сообщения и ответа в общую БД PostgreSQL
        var chatEntry = new ChatMessage
        {
            UserId = request.UserId,
            CourseId = course?.Id,
            UserMessage = request.Message.Trim(),
            AiReply = reply,
            CreatedAt = DateTime.UtcNow
        };

        _db.ChatMessages.Add(chatEntry);
        await _db.SaveChangesAsync();

        _logger.LogInformation("AI-преподаватель ответил ученику {StudentName} (ID={UserId})", studentName, request.UserId);

        return Ok(new
        {
            chatEntry.Id,
            chatEntry.UserId,
            StudentName = studentName,
            CourseTitle = course?.Title ?? "Общая консультация",
            chatEntry.UserMessage,
            chatEntry.AiReply,
            chatEntry.CreatedAt
        });
    }

    [HttpGet("history/{userId:int}")]
    public async Task<IActionResult> GetHistory(int userId)
    {
        var messages = await _db.ChatMessages
            .Where(m => m.UserId == userId)
            .OrderBy(m => m.CreatedAt)
            .ToListAsync();

        _logger.LogInformation("Запрошена история чата для UserId={UserId}. Сообщений: {Count}", userId, messages.Count);
        return Ok(messages);
    }

    private static string GenerateTeacherReply(string studentName, string skillLevel, CourseDto? course, string question)
    {
        var q = question.ToLowerInvariant();
        var courseContext = course != null
            ? $" в рамках курса «{course.Title}»"
            : "";

        string advice;
        if (q.Contains("переменн") || q.Contains("тип"))
        {
            advice = "Переменная — это именованная область памяти для хранения данных. Советую называть переменные осмысленно (например, `userAge`, а не `x`) и сразу проверять их тип на небольшом примере кода.";
        }
        else if (q.Contains("цикл") || q.Contains("for") || q.Contains("while"))
        {
            advice = "Циклы позволяют повторять блок кода многократно. Используйте `for`, когда заранее знаете количество шагов или перебираете список, и `while`, когда ждёте выполнения определённого условия. Обязательно следите за условием выхода!";
        }
        else if (q.Contains("функц") || q.Contains("метод"))
        {
            advice = "Функция разбивает сложную задачу на маленькие переиспользуемые шаги. Хорошая функция делает ровно одно действие, принимает понятные аргументы и возвращает результат через `return`.";
        }
        else if (q.Contains("ошибк") || q.Contains("баг") || q.Contains("не работает"))
        {
            advice = "Не переживайте из-за ошибок — это нормальная часть разработки! Прочитайте текст исключения снизу вверх, проверьте строку, на которую указывает компилятор/интерпретатор, и выведите промежуточные значения переменных.";
        }
        else
        {
            advice = "Отличный вопрос! Разбейте задачу на 3 простых шага: 1) определите входные данные, 2) опишите логику преобразования по шагам, 3) проверьте результат на простом тестовом примере. Напишите небольшой фрагмент кода, и мы разберём его вместе.";
        }

        return $"Привет, {studentName}! (Уровень: {skillLevel}). По твоему вопросу{courseContext}: {advice}";
    }
}
