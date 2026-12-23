using Microsoft.AspNetCore.Mvc;

namespace Challenge.Api.Controllers;

/// <summary>
/// Проверка, что приложение запущено и отвечает.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class HealthController : ControllerBase
{
    /// <summary>
    /// Возвращает 200, если приложение живо.
    /// </summary>
    /// <remarks>
    /// Не требует авторизации и не обращается к базе данных: отвечает только
    /// за то, что процесс запущен и принимает запросы.
    /// </remarks>
    /// <response code="200">Приложение живо.</response>
    [HttpGet]
    [ProducesResponseType(typeof(HealthResponse), StatusCodes.Status200OK)]
    public IActionResult Get()
    {
        return Ok(new HealthResponse("ok", DateTime.UtcNow));
    }
}

/// <summary>Ответ эндпоинта health.</summary>
/// <param name="Status">Всегда "ok", если приложение отвечает.</param>
/// <param name="TimeUtc">Время сервера (UTC).</param>
public record HealthResponse(string Status, DateTime TimeUtc);
