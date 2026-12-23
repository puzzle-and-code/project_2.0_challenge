using System.Reflection;
using Challenge.Application;
using Challenge.Infrastructure;
using Microsoft.OpenApi.Models;

const string FrontendCorsPolicy = "Frontend";

var builder = WebApplication.CreateBuilder(args);

// Слои: Api -> Application, Infrastructure. Каждый слой регистрирует свои сервисы сам.
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();

// --- CORS ---
// Разрешённые адреса фронтенда берутся из конфигурации (Cors:AllowedOrigins):
// в dev это локальный Vite, в prod адрес задаётся переменной окружения.
var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? Array.Empty<string>();

builder.Services.AddCors(options =>
{
    options.AddPolicy(FrontendCorsPolicy, policy => policy
        .WithOrigins(allowedOrigins)
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials());
});

// --- Swagger / OpenAPI ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Challenge API",
        Version = "v1",
        Description = "API платформы конкурса «Вызов»."
    });

    // Подхватываем /// summary из кода, чтобы в Swagger были описания эндпоинтов.
    var xmlPath = Path.Combine(
        AppContext.BaseDirectory,
        $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

// Swagger UI — только в Development.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(FrontendCorsPolicy);

app.MapControllers();

app.Run();

// Нужен, чтобы интеграционные тесты могли запускать приложение (WebApplicationFactory<Program>).
public partial class Program;
