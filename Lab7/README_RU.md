# Lab7.4 — как открыть, собрать и запустить проект

**Открывать нужно всю папку `Lab7.4`, а не отдельный файл `Program.cs` и не только папку `WebLabsV06`.** В корне этой папки находится решение `WebLabsV06.sln`, а внутри `.vscode` уже настроены сборка и запуск.

## Правильный запуск в VS Code

1. Распакуйте архив целиком.
2. В VS Code выберите **File → Open Folder** и укажите папку `Lab7.4` — ту, в которой лежат `WebLabsV06.sln`, `WebLabsV06`, `WebLabsV06.DAL` и `.vscode`.
3. Откройте **Terminal → New Terminal**. Убедитесь, что терминал находится в корне `Lab7.4`.
4. Один раз выполните:

   ```powershell
   dotnet restore .\WebLabsV06.sln
   ```

5. Для сборки нажмите **Ctrl+Shift+B** и выберите `Lab7.4: Build solution` (эта задача уже настроена как сборка по умолчанию).
6. Для запуска нажмите **F5** и выберите `Lab7.4: Launch WebLabsV06`, либо выполните в терминале:

   ```powershell
   dotnet run --project .\WebLabsV06\WebLabsV06.csproj
   ```

Сайт использует `http://localhost:5000`.

## Важно: не собирайте Program.cs отдельно

**Не запускайте** команду `dotnet build Program.cs` и не используйте команду расширения VS Code **Build Active File / Сборка активного файла** для `Program.cs`.

`Program.cs` — исходный файл внутри ASP.NET Core-проекта, а не самостоятельный проект. При сборке отдельного `.cs`-файла .NET 10 может создать временный `Program.cs.csproj`. Тогда он не подключает `Microsoft.AspNetCore`, Entity Framework Core и проект `WebLabsV06.DAL`; ошибки `CS0234` и `CS0246` относятся именно к этой неправильной сборке.

Правильно собирать решение или файл проекта:

```powershell
# Из корневой папки Lab7.4:
dotnet build .\WebLabsV06.sln

# Либо только веб-проект (сборка автоматически подтянет DAL по ProjectReference):
dotnet build .\WebLabsV06\WebLabsV06.csproj
```

Предупреждение `NU1903` о `Microsoft.DotNet.ILCompiler 10.0.12` в логе сборки `Program.cs.csproj` также относится к сгенерированному проекту для отдельного файла, а не к пакетам этой лабораторной. В самой лабораторной используются пакеты Entity Framework Core / Identity версии `8.0.34`.

## Если VS Code всё ещё пытается собирать Program.cs

- Проверьте, что через **File → Open Folder** открыта именно папка `Lab7.4`.
- В терминале выполните `dotnet build .\WebLabsV06.sln` из корня `Lab7.4`.
- Если в папке `WebLabsV06` появился посторонний `Program.cs.csproj`, созданный предыдущей попыткой сборки отдельного файла, удалите только этот файл. Не удаляйте `WebLabsV06.csproj`.

## Проверка LocalDB

Перед первым запуском проверьте наличие SQL Server Express LocalDB:

```powershell
sqllocaldb info
sqllocaldb info MSSQLLocalDB
```

Если команда `sqllocaldb` не найдена, установите компонент **SQL Server Express LocalDB** (не только SSMS). Строка подключения находится в `WebLabsV06/appsettings.json`. При первом успешном подключении приложение автоматически применит миграцию и создаст базу `WebLabsV06_Identity`.

Демонстрационные учётные записи:

| Пользователь | Пароль | Роль |
|---|---|---|
| `user@mail.ru` | `123456` | обычная |
| `admin@mail.ru` | `123456` | `admin` |

## Состав решения

- `WebLabsV06` — ASP.NET Core MVC, Razor Pages, Identity UI, существующие страницы каталога и корзины.
- `WebLabsV06.DAL` — `ApplicationUser`, `ApplicationDbContext`, Entity Framework Core и миграции.
- `WebLabsV06.Tests` — xUnit-тесты трёх MVC-контроллеров.
- `WebLabsV06.sln` — общее решение, которое нужно собирать и тестировать.

### Проверка Identity в браузере

- Вход: `http://localhost:5000/Identity/Account/Login`
- Регистрация: `http://localhost:5000/Identity/Account/Register`
- Для проверки входа используйте `user@mail.ru` / `123456`.
- Для регистрации нового пользователя укажите полный email (например, `newuser@example.com`), а не только `user`; пароль и подтверждение должны совпадать и содержать не менее 6 символов.
- Учётная запись `user@mail.ru` уже создаётся автоматически, поэтому её нужно использовать для входа, а не регистрировать повторно.

## Модульные тесты контроллеров

В решение добавлен проект `WebLabsV06.Tests` на xUnit. Тесты проверяют MVC-действия напрямую, без запуска веб-сервера и без подключения к SQL Server LocalDB. Поэтому тестирование контроллеров не изменяет и не очищает рабочую базу приложения.

Проверяются следующие действия:

- `HomeController.Index`: результат `ViewResult`, заголовок и текст страницы, состав списка `SelectList`, передача выбранного значения;
- `HomeController.Error`: результат и заголовок страницы ошибки;
- `ProductController.Index` и `ProductController.UserProducts`: возврат представления и заголовки;
- `CartController.Index`: возврат представления и заголовок корзины.

Запуск всех тестов из корневой папки `Lab7.4`:

```powershell
dotnet test .\WebLabsV06.sln
```

Запуск только тестового проекта:

```powershell
dotnet test .\WebLabsV06.Tests\WebLabsV06.Tests.csproj
```

В VS Code можно выбрать задачу **Lab7.4: Run controller tests** через `Terminal → Run Task`.

Тесты являются модульными: они проверяют поведение самих MVC-контроллеров, но не заменяют интеграционную проверку маршрутов, Razor-представлений, Identity и LocalDB в браузере.


## История Git

Репозиторий включён в архив вместе с историей коммитов. Основная ветка — `main`.

- `feature/controller-tests` — добавление xUnit-тестов и документации;
- `fix/controller-tests` — исправление вызовов `HomeController.Index(int? selectedItem)`, проверка элементов `SelectList` и нормализация файла решения.

Обе рабочие ветки влиты в `main` отдельными merge-коммитами без перемотки истории. Посмотреть граф можно командой:

```powershell
git log --oneline --graph --decorate --all
git branch -a
```

### Исправление перечисления элементов SelectList

В тесте `HomeControllerTests.Index_PopulatesSelectListWithThreeExpectedItems` элементы `SelectList.Items` приводятся к `SelectListItem` через `Cast<SelectListItem>()` перед вызовом `ToArray()`. Это необходимо, поскольку свойство `Items` имеет негeneric-тип `IEnumerable`.
