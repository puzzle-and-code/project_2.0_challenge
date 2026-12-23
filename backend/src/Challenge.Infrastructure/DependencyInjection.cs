using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Challenge.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Регистрирует сервисы слоя Infrastructure (база данных, внешние сервисы).
    /// Пока пусто. Строка подключения к базе будет читаться из
    /// ConnectionStrings:Default — её значение задаётся через user-secrets
    /// или переменную окружения, в git оно не попадает.
    /// </summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        return services;
    }
}
