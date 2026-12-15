# Лабораторная работа №4 — ASP.NET Core Identity (продолжение WebLabsV06)

Проект создан на основе последней рабочей версии лабораторной работы №3. Сохранены MVC-контроллеры, страницы каталога и корзины, компонент меню, компонент корзины, общий макет и статические файлы. Добавлены ASP.NET Core Identity, EF Core и SQL Server LocalDB.

## Что реализовано

- Отдельная библиотека `WebLabsV06.DAL` с `ApplicationUser : IdentityUser` и `ApplicationDbContext : IdentityDbContext<ApplicationUser>`.
- SQL Server LocalDB: база `WebLabsV06_Identity`.
- Миграция `InitialIdentity`, создающая стандартные таблицы ASP.NET Core Identity. При старте приложение выполняет `Database.MigrateAsync()`.
- Начальная роль `admin` и две учётные записи из методички.
- Страницы `/Identity/Account/Login`, `/Identity/Account/Register`, `/Identity/Account/Logout` и `/Identity/Account/AccessDenied`.
- Панель пользователя показывает имя вошедшего пользователя; для неавторизованного пользователя отображаются ссылки входа и регистрации. Выход выполняется POST-запросом с antiforgery-токеном.
- Страница `/Admin` доступна только пользователю с ролью `admin`.
- Пути cookie перенаправляют на страницы Login и Logout.
- Если LocalDB не установлен или недоступен, приложение делает три попытки подключения, записывает итоговую ошибку в консоль, но не прекращает запуск. После установки LocalDB и следующего запуска миграция и заполнение выполнятся автоматически. При первом создании автоматического экземпляра LocalDB первое подключение иногда может завершиться тайм-аутом, поэтому предусмотрены повторные попытки. Если база недоступна, страницы входа и регистрации показывают понятное сообщение вместо необработанной ошибки; для фактической авторизации LocalDB всё равно необходимо установить.

## Демонстрационные учётные записи

| Пользователь | Пароль | Роль |
|---|---|---|
| `user@mail.ru` | `123456` | обычный пользователь |
| `admin@mail.ru` | `123456` | `admin` |

Это учебные пароли из методических указаний. Не используйте их в реальном приложении.

## Требования для запуска

- .NET 8 SDK (или более новый SDK, поддерживающий `net8.0`).
- SQL Server Express LocalDB.

Строка подключения находится в `WebLabsV06/appsettings.json`:

```text
Server=(localdb)\MSSQLLocalDB;Database=WebLabsV06_Identity;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
```

## Запуск в PowerShell и VS Code

Откройте в VS Code всю папку `Lab7.4` (родительскую папку, где лежат `WebLabsV06.sln`, `WebLabsV06` и `WebLabsV06.DAL`), а не отдельный `Program.cs`.

Из корневой папки `Lab7.4` выполните:

```powershell
dotnet restore .\WebLabsV06.sln
dotnet build .\WebLabsV06.sln
dotnet run --project .\WebLabsV06\WebLabsV06.csproj
```

В VS Code сборка по умолчанию настроена через `Ctrl+Shift+B` → `Lab7.4: Build solution`; запуск — через `F5` → `Lab7.4: Launch WebLabsV06`.

Не запускайте `dotnet build Program.cs` / «Build Active File»: `Program.cs` является частью веб-проекта и должен собираться через `.sln` или `WebLabsV06.csproj`. Приложение использует `http://localhost:5000` из `Properties/launchSettings.json`.

## Проверка LocalDB

До запуска проверьте наличие LocalDB:

```powershell
sqllocaldb info
sqllocaldb info MSSQLLocalDB
```

Если команда `sqllocaldb` не найдена, сначала проверьте наличие файла утилиты:

```powershell
Get-ChildItem 'C:\Program Files\Microsoft SQL Server' -Filter SqlLocalDB.exe -Recurse -ErrorAction SilentlyContinue
```

Если файл найден, запустите его по полному пути или добавьте его каталог в `PATH`. Если файл не найден, установите именно компонент **SQL Server Express LocalDB** (не только SSMS): через Visual Studio Installer → Modify → Individual components → SQL Server Express LocalDB либо через установщик SQL Server Express с выбором LocalDB. Затем откройте новое окно PowerShell и повторите проверку.

После запуска приложение само применит миграцию и создаст базу. В SQL Server Object Explorer или SSMS подключитесь к `(localdb)\MSSQLLocalDB`, затем откройте базу `WebLabsV06_Identity`.

## Проверка задания

1. Откройте `/` — прежняя главная страница должна сохраниться.
2. Откройте `/Product`, `/Product/UserProducts`, `/Cart` — прежние страницы продолжают работать.
3. Откройте `/Identity/Account/Register` и зарегистрируйте нового пользователя.
4. Войдите как `user@mail.ru` / `123456`: в меню появится реальное имя пользователя.
5. Откройте `/Admin` обычным пользователем — доступ будет запрещён и произойдёт перенаправление на вход.
6. Выйдите и войдите как `admin@mail.ru` / `123456`, затем откройте `/Admin` — доступ разрешён.
7. Выйдите через пункт «Выйти» в пользовательском меню.

## Миграции вручную (при необходимости)

Миграция уже включена в DAL и применяется автоматически при запуске. Для последующих изменений модели можно использовать `dotnet-ef` версии 8.0.34:

```powershell
dotnet tool install --global dotnet-ef --version 8.0.34
dotnet ef migrations add MigrationName --project .\WebLabsV06.DAL\WebLabsV06.DAL.csproj --startup-project .\WebLabsV06\WebLabsV06.csproj
dotnet ef database update --project .\WebLabsV06.DAL\WebLabsV06.DAL.csproj --startup-project .\WebLabsV06\WebLabsV06.csproj
```

Git и unit-тесты не добавлены, поскольку методические указания к этой части лабораторной их не требуют.
