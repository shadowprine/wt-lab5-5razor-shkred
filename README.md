# WT-5 — Music Library (Razor Pages)

Лабораторная работа WT-5 по Web-технологиям. Вариант № 13 — музыкальный сервис / медиатека.

## Стек

- C# / .NET 8
- ASP.NET Core Razor Pages
- Razor Page + PageModel, обработчики `OnGet()` и `OnPost()`
- Bootstrap 5.3 и Bootstrap Icons
- Docker / Render Web Service

## Возможности

- главная страница со статистикой медиатеки;
- каталог из семи тестовых треков;
- поиск по названию, исполнителю и альбому;
- фильтрация по жанру;
- подробная страница трека;
- создание, редактирование и удаление записей;
- серверная и клиентская валидация;
- общее in-memory хранилище `Data/TrackStore.cs`;
- адаптивный интерфейс и единый Razor Layout.

## Основные маршруты

- `/` — главная;
- `/Tracks/Index` — медиатека;
- `/Tracks/Create` — добавление;
- `/Tracks/Details?id=1` — подробности;
- `/Tracks/Edit?id=1` — редактирование;
- `/Tracks/Delete?id=1` — удаление.

## Локальный запуск

Требуется .NET 8 SDK.

```powershell
dotnet restore
dotnet build
dotnet run
```

Откройте URL, указанный в выводе `dotnet run` (профиль Visual Studio использует `http://localhost:5185`).

## Docker

```powershell
docker build -t wt-lab5-music .
docker run --rm -p 10000:10000 -e PORT=10000 wt-lab5-music
```

Откройте `http://localhost:10000`.

## Хранение данных

Согласно WT-5 база данных не используется. Данные хранятся в общей статической коллекции `TrackStore` и доступны всем страницам в течение работы приложения. После перезапуска экземпляра приложения изменения сбрасываются. В WT-8 хранилище будет заменено PostgreSQL и Entity Framework Core.

## Публикация

Render: Web Service, Runtime Docker, ветка `main`. Приложение учитывает переменную окружения `PORT` и слушает `0.0.0.0`.

GitHub: https://github.com/shadowprine/wt-lab5-5razor-shkred

Render URL: будет добавлен после фактической публикации.
