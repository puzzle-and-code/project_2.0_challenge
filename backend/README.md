# Backend

Серверное приложение платформы учебных заданий.

| Поле | Значение |
| --- | --- |
| Стек | C#, .NET 8, ASP.NET Core |
| Swagger (dev) | <http://localhost:5080/swagger> |
| Health | `GET http://localhost:5080/api/health` |
| Статус | Каркас: слои, конфигурация, Swagger и health. Доменных ручек пока нет |

## Что понадобится

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (проверка: `dotnet --version`, версия `8.x`).
- Visual Studio 2022 или любой редактор. Для запуска из консоли достаточно SDK.

## Локальный запуск

Одной командой из корня репозитория:

```
dotnet run --project backend/src/Challenge.Api
```

Из папки `backend` то же самое: `dotnet run --project src/Challenge.Api`.

Команда использует профиль `http` из `Properties/launchSettings.json`: окружение `Development`, адрес `http://localhost:5080`, браузер откроется сразу на Swagger. Через Visual Studio: открыть `backend/Challenge.sln`, стартовый проект `Challenge.Api`, запуск `F5`.

Сборка всего решения: `dotnet build backend/Challenge.sln`.

После запуска:

| Что | Адрес |
| --- | --- |
| Swagger UI (только Development) | <http://localhost:5080/swagger> |
| OpenAPI-контракт (JSON) | <http://localhost:5080/swagger/v1/swagger.json> |
| Health | <http://localhost:5080/api/health> |

`GET /api/health` отвечает `200` и телом `{ "status": "ok", "timeUtc": "..." }`, если приложение живо. Авторизация не нужна, базу данных эндпоинт не трогает.

## Структура решения

```
backend/
  Challenge.sln
  src/
    Challenge.Api              точка входа: Program.cs, контроллеры, Swagger, CORS, конфиги
    Challenge.Application      сценарии использования (зависит от Domain)
    Challenge.Domain           сущности и правила предметной области (ни от чего не зависит)
    Challenge.Infrastructure   база данных и внешние сервисы (зависит от Application)
```

Направление зависимостей: `Api → Application, Infrastructure`; `Infrastructure → Application`; `Application → Domain`. `Domain` не ссылается ни на один другой проект. Каждый слой регистрирует свои сервисы методом `AddApplication` / `AddInfrastructure`, вызываемым из `Program.cs`.

## Окружения: dev и prod

Окружение задаётся переменной `ASPNETCORE_ENVIRONMENT` (`Development` или `Production`). Настройки читаются слоями, каждый следующий переопределяет предыдущий:

1. `appsettings.json` — общие значения, без секретов;
2. `appsettings.{Environment}.json` — `appsettings.Development.json` или `appsettings.Production.json`;
3. user-secrets (только `Development`);
4. переменные окружения.

| Окружение | Swagger | Логи | CORS (адреса фронтенда) |
| --- | --- | --- | --- |
| Development | включён | Debug | `http://localhost:5173`, `http://127.0.0.1:5173` (локальный Vite) |
| Production | выключен | Warning | список пуст, задаётся переменной окружения |

Запуск в Production локально (PowerShell):

```
$env:ASPNETCORE_ENVIRONMENT = "Production"
dotnet run --project backend/src/Challenge.Api --no-launch-profile --urls http://localhost:5080
```

В Git Bash: `ASPNETCORE_ENVIRONMENT=Production dotnet run --project backend/src/Challenge.Api --no-launch-profile --urls http://localhost:5080`. В этом режиме `/swagger` возвращает 404, а `/api/health` работает.

## Секреты и строки подключения

В git лежат только пустые значения (`ConnectionStrings:Default` пустая). Реальные значения хранятся вне репозитория.

Локально через user-secrets (из корня репозитория):

```
dotnet user-secrets set "ConnectionStrings:Default" "<строка подключения>" --project backend/src/Challenge.Api
dotnet user-secrets list --project backend/src/Challenge.Api
```

На сервере — через переменные окружения; вложенность в именах обозначается двойным подчёркиванием:

```
ConnectionStrings__Default=<строка подключения>
Cors__AllowedOrigins__0=https://адрес-фронтенда
```

Файлы `.env`, `appsettings.*.local.json` и ключи в репозиторий не попадают (см. `.gitignore`).

## CORS

Фронтенд на локальном Vite (`http://localhost:5173`) ходит в API напрямую: в Development эти адреса разрешены в `appsettings.Development.json`. Разрешены любые заголовки и методы, cookies передаются (`AllowCredentials`). Чтобы разрешить другой адрес, добавьте его в `Cors:AllowedOrigins` (в Production — через переменную `Cors__AllowedOrigins__0`, `__1` и так далее).

[Корневой README](../README.md) · [Frontend](../frontend/README.md)
