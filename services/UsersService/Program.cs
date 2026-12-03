using Microsoft.EntityFrameworkCore;
using UsersService.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? Environment.GetEnvironmentVariable("DATABASE_URL")
    ?? "Host=localhost;Port=5432;Database=learnsphere;Username=postgres;Password=postgres";

builder.Services.AddDbContext<UsersDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddControllers();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<UsersDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    for (int attempt = 1; attempt <= 10; attempt++)
    {
        try
        {
            db.Database.EnsureCreated();
            logger.LogInformation("UsersService успешно подключился к PostgreSQL.");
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
