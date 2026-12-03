using Yarp.ReverseProxy.Configuration;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

var usersUrl   = Environment.GetEnvironmentVariable("USERS_SERVICE_URL")   ?? "http://users-service:8080";
var coursesUrl = Environment.GetEnvironmentVariable("COURSES_SERVICE_URL") ?? "http://courses-service:8080";
var aiUrl      = Environment.GetEnvironmentVariable("AI_SERVICE_URL")      ?? "http://ai-teacher-service:8080";

var routes = new[]
{
    new RouteConfig { RouteId = "users-route",   ClusterId = "users-cluster",   Match = new RouteMatch { Path = "/api/users/{**catch-all}" } },
    new RouteConfig { RouteId = "courses-route", ClusterId = "courses-cluster", Match = new RouteMatch { Path = "/api/courses/{**catch-all}" } },
    new RouteConfig { RouteId = "ai-route",      ClusterId = "ai-cluster",      Match = new RouteMatch { Path = "/api/ai/{**catch-all}" } }
};

var clusters = new[]
{
    new ClusterConfig { ClusterId = "users-cluster",   Destinations = new Dictionary<string, DestinationConfig> { { "destination1", new DestinationConfig { Address = usersUrl } } } },
    new ClusterConfig { ClusterId = "courses-cluster", Destinations = new Dictionary<string, DestinationConfig> { { "destination1", new DestinationConfig { Address = coursesUrl } } } },
    new ClusterConfig { ClusterId = "ai-cluster",      Destinations = new Dictionary<string, DestinationConfig> { { "destination1", new DestinationConfig { Address = aiUrl } } } }
};

builder.Services.AddReverseProxy().LoadFromMemory(routes, clusters);
builder.Services.AddCors(options => options.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var app = builder.Build();

app.UseCors();
app.MapGet("/api/health", () => Results.Ok(new
{
    status = "ok",
    gateway = "LearnSphere API Gateway",
    upstreams = new { usersUrl, coursesUrl, aiUrl }
}));
app.MapReverseProxy();
app.Run();
