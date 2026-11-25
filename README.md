# Library API

Навчальний фінальний проєкт: REST API каталогу бібліотеки на ASP.NET Core (.NET 10),
контролери та Clean Architecture.

## Стан реалізації

Реалізовано **етап 1: каркас і Domain**. API запускається, але бізнес-ендпоїнтів
поки немає, тому запити повертають 404. База даних ще не підключена.
Тестові проєкти поки є каркасом, тестових сценаріїв немає.

Наступні етапи виконуються лише після окремої команди:

1. Каркас і Domain: реалізовано.
2. Infrastructure, контракти Application, EF Core, міграції та PostgreSQL.
3. Команди, валідація, транзакції, контролери, DTO, OpenAPI UI, CORS.
4. Інтеграційні тести з Testcontainers та фінальне оформлення.

## Тема й мапінг ролей

| Роль специфікації | Модель бібліотеки | Поля й призначення |
| --- | --- | --- |
| Main | `Book` | `BookId`, `Title`, `Description`, `CreatedAt`, nullable `UpdatedAt`, `Attributes` |
| Group | `Category` | `CategoryId`, `Name`, `CreatedAt` |
| Link | `BookCategory` | Складений ключ `CategoryId + BookId`, без окремого surrogate Id |
| Attachment | `BookImage` | `BookImageId`, `OriginalName`, `BookId` |
| Attributes | `BookAttributes` | Nullable `Author`, `Isbn`, `PublicationYear` |

Кожен простий ідентифікатор є `sealed record` над `Guid` з фабриками `New()` і
`Empty()`. Link використовує два типізовані зовнішні ключі, а не четвертий Guid.
Сутності мають приватні конструктори, фабрики `New(...)` і приватні setters.
Атрибути мають value equality та фабрику `Empty()`.

`Book.UpdateDetails(...)` змінює дані й установлює `UpdatedAt` у UTC.
`SyncCategories(...)` зберігає потрібні зв'язки, видаляє зайві й додає нові без
дублікатів; `AddImage(...)` додає зображення з Id поточної книги.
Колекції доступні лише для читання. Нові сутності отримують `CreatedAt` у UTC,
а нова книга має `UpdatedAt = null`.

Унікальність `Title`/`Name`, FK, каскади та JSONB будуть налаштовані в етапі 2.
Перевірка довжин, обов'язкових значень і порожніх Guid через FluentValidation
буде додана в етапі 3. Наразі фабрики очікують коректні вхідні дані.

## Структура й залежності

```text
src/
  Domain/                  сутності, Id, value object; без залежностей
  Application/             -> Domain
  Infrastructure/          -> Application, Domain
  Api/                     -> Application, Infrastructure
tests/
  Api.Tests.Integration/   -> Tests.Common, Tests.Data
  Tests.Common/            -> Api, Infrastructure
  Tests.Data/              -> Domain
```

Композиція в `Program.cs`: `AddApplicationServices()`,
`AddInfrastructureServices(configuration)`, `AddApiServices()`.
Domain не містить DI-реєстрації: у ньому немає сервісів і залежностей від DI.
`Program` відкритий для майбутнього `WebApplicationFactory<Program>`.

## Збірка та запуск каркаса

Потрібен .NET SDK 10.0. `global.json` дозволяє стабільні feature bands .NET 10.
Перший restore потребує доступу до NuGet.
Команди виконувати з папки цього README:

```powershell
dotnet build Library.sln -m:1
dotnet run --project src/Api -- --urls http://localhost:5080
```

Зараз на `http://localhost:5080` працює лише хост ASP.NET Core. Контролери з
маршрутами `/categories`, `/books` і `/books/{id}/images` з'являться в етапі 3.
OpenAPI UI буде доступний лише в Development.

## Локальний PostgreSQL

Потрібен Docker із підтримкою Linux containers:

```powershell
docker compose up -d --wait postgres
docker compose ps
```

Compose запускає PostgreSQL 17 на `127.0.0.1:5432`, зберігає дані в named volume
і перевіряє готовність через `pg_isready`. Якщо порт зайнятий, змініть порт хоста
в `compose.yaml` і відповідний порт у рядку підключення.

Параметри `library` / `library_dev_only` є лише відкритими локальними dev-значеннями.
Після підключення EF Core в етапі 2 рядок можна передати через конфігурацію:

```powershell
$env:ConnectionStrings__Database = 'Host=localhost;Port=5432;Database=library;Username=library;Password=library_dev_only'
```

Зупинення зі збереженням даних:

```powershell
docker compose down
```

## План бібліотек і тестів

На відповідних етапах будуть додані MediatR **12.x**, FluentValidation,
LanguageExt.Core (`Option`, `Either`), Npgsql EF Core,
EFCore.NamingConventions, OpenAPI з UI, xUnit,
Microsoft.AspNetCore.Mvc.Testing, Testcontainers.PostgreSql та Shouldly.

В етапі 4 інтеграційні тести запускатимуть власний PostgreSQL-контейнер;
локальна БД з Compose їм не потрібна. Команда після реалізації тестів:

```powershell
dotnet test Library.sln -m:1
```

До етапу 4 ця команда не підтверджує поведінку API, оскільки тестів ще немає.

## Git

Окремий репозиторій цього проєкту знаходиться в `library-final`.
Коміти мають Conventional Commits англійською; перед кожним виконується збірка.
Історія не переписується. Публікація етапу потребує доступної авторизації GitHub.
Реальні паролі й токени не зберігати в репозиторії; `.env` та локальні
`appsettings.*.Local.json` виключені з Git.
