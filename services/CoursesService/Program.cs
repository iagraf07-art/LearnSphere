using CoursesService.Data;
using CoursesService.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? Environment.GetEnvironmentVariable("DATABASE_URL")
    ?? "Host=localhost;Port=5432;Database=learnsphere;Username=postgres;Password=postgres";

builder.Services.AddDbContext<CoursesDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddControllers();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CoursesDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    for (int attempt = 1; attempt <= 10; attempt++)
    {
        try
        {
            db.Database.EnsureCreated();
            if (!db.Courses.Any())
            {
                db.Courses.AddRange(
                    new Course { Title = "Основы Python", Slug = "python-basics", Description = "Изучи переменные, типы данных, условия, циклы и функции на практических примерах.", Level = "Начальный", Category = "Программирование", IsPublished = true },
                    new Course { Title = "Основы HTML и CSS", Slug = "html-css-basics", Description = "Создай свою первую веб-страницу и научись оформлять её с помощью CSS.", Level = "Начальный", Category = "Веб-разработка", IsPublished = true },
                    new Course { Title = "JavaScript с нуля", Slug = "javascript-start", Description = "Познакомься с переменными, функциями, массивами и интерактивностью сайтов.", Level = "Начальный", Category = "Программирование", IsPublished = true }
                );
                db.SaveChanges();
                logger.LogInformation("Стартовые 3 курса LearnSphere добавлены в PostgreSQL.");
            }
            logger.LogInformation("CoursesService успешно подключился к PostgreSQL.");
            break;
        }
        catch (Exception ex)
        {
            logger.LogWarning("Попытка {Attempt}/10 подключения к БД: {Message}", attempt, ex.Message);
            Thread.Sleep(3000);
        }
    }
}

app.MapControllers();
app.Run();
