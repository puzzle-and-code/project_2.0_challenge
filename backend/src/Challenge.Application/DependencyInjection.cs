using Microsoft.Extensions.DependencyInjection;

namespace Challenge.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Регистрирует сервисы слоя Application. Пока пусто: сценарии
    /// использования появятся вместе с первыми доменными ручками.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        return services;
    }
}
