# Описание

Введите название и нажмите Enter или «Добавить». 
Нельзя сохранять пустое название.

## Запуск

```sh
dotnet restore
dotnet build
dotnet tool restore
dotnet ef database update -p TaskManager.Infrastructure -- --environment Development
dotnet run --project TaskManager.Desktop
```

## Настройки PostgreSQL

Перед первым запуском примените миграции к базе Development.
Использовался PostgreSQL 11 и параметры из `Configuration/appsettings.Development.json` и `Configuration/appsettings.Testing.json`.
Пароли хранятся в файле `%APPDATA%\postgresql\pgpass.conf`, порядок полей — `сервер:порт:база:пользователь:пароль`. 
Первая строка для соединеия с базой postgres, для создания базы при первом применении миграции.
Вторая строка Development, третья — Testing.

~~~text
localhost:5432:postgres:postgres:ВАШ_ПАРОЛЬ
localhost:5432:taskmanager_dev:postgres:ВАШ_ПАРОЛЬ
localhost:5432:taskmanager_testing:postgres:ВАШ_ПАРОЛЬ
~~~

Пароли хранятся открытым текстом.

### Окружения

Выбирается аргументом --environment <имя> или --environment=<имя>. Development по умолчанию. 

| Окружение | База | Логирование |
|---|---|---|
| Development | taskmanager_dev | Information |
| Testing | taskmanager_testing | Debug |
| PreProduction | taskmanager_preproduction | Information |
| Production | taskmanager | Warning |

Пример запуска:

~~~powershell
dotnet run --project TaskManager.Desktop --environment Development
dotnet run --project TaskManager.Desktop --environment Testing
~~~

### Миграции

Миграции применяются вручную.
Первая миграция создаёт базу и таблицы, поэтому в pgpass.conf должна быть строка для соединения с базой postgres.
Замените Development на нужное окружение (Testing, PreProduction или Production) и проверьте строку подключения перед обновлением.

~~~sh
dotnet tool restore
dotnet ef database update -p TaskManager.Infrastructure -- --environment Development
~~~

## Архитектура и реализация

- Название очищается от внешних пробелов, пустая строка и длина свыше 100 символов отклоняются. 
- TaskManager.Infrastructure содержит конфигурацию IEntityTypeConfiguration, контексты и репозиторий. 
- Репозиторий создаёт отдельный контекст через IDbContextFactory для каждой операции и освобождает его по завершении. Фильтр IsDeleted исключает удалённые записи.
- TaskManager.Desktop использует MVVM, CommunityToolkit.Mvvm, Microsoft DI и ILogger. 
- Общий обработчик подключён к диспетчеру Avalonia.
- Таблица с фиксированной шапкой реализована на Grid и ItemsControl.

## Проверки

```sh
dotnet test
```

TaskManager.Tests содержит два теста. 
Первый проверяет, что нельзя добавить задачу с пустым Title. 
Второй сохраняет задачу и читает её. 
Тесты всегда используют профиль Testing.

## Ссылки на используемые репы

https://github.com/AvaloniaCommunity/awesome-avalonia

https://cleanarchitecture.jasontaylor.dev/docs/getting-started/
