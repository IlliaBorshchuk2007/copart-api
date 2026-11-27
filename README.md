# Copart Auction API

Навчальний фінальний проєкт: REST API каталогу автомобільних лотів у тематиці Copart на ASP.NET Core (.NET 10),
контролери та Clean Architecture.

## Стан реалізації

Реалізовано **етапи 1–2: каркас, Domain, Infrastructure та БД**. API запускається,
автоматично застосовує міграції PostgreSQL, але бізнес-ендпоїнтів поки немає,
тому запити повертають 404.
Тестові проєкти поки є каркасом, тестових сценаріїв немає.

Наступні етапи виконуються лише після окремої команди:

1. Каркас і Domain: реалізовано.
2. Infrastructure, контракти Application, EF Core, міграції та PostgreSQL: реалізовано.
3. Команди, валідація, транзакції, контролери, DTO, OpenAPI UI, CORS.
4. Інтеграційні тести з Testcontainers та фінальне оформлення.

## Тема й мапінг ролей

| Роль специфікації | Модель Copart | Поля й призначення |
| --- | --- | --- |
| Main | `AuctionLot` | `AuctionLotId`, `Title`, `Description`, `CreatedAt`, nullable `UpdatedAt`, `Attributes` |
| Group | `VehicleCategory` | `VehicleCategoryId`, `Name`, `CreatedAt` |
| Link | `LotCategory` | Складений ключ `VehicleCategoryId + AuctionLotId`, без окремого surrogate Id |
| Attachment | `LotImage` | `LotImageId`, `OriginalName`, `AuctionLotId` |
| Attributes | `VehicleAttributes` | Nullable `Make`, `Model`, `Year`, `Mileage` |

Кожен простий ідентифікатор є `sealed record` над `Guid` з фабриками `New()` і
`Empty()`. Link використовує два типізовані зовнішні ключі, а не четвертий Guid.
Сутності мають приватні конструктори, фабрики `New(...)` і приватні setters.
Атрибути мають value equality та фабрику `Empty()`.

`AuctionLot.UpdateDetails(...)` змінює дані й установлює `UpdatedAt` у UTC.
`SyncCategories(...)` зберігає потрібні зв'язки, видаляє зайві й додає нові без
дублікатів; `AddImage(...)` додає зображення з Id поточного лота.
Колекції доступні лише для читання. Нові сутності отримують `CreatedAt` у UTC,
а новий лот має `UpdatedAt = null`.

Унікальність `Title`/`Name`, FK, каскади та JSONB налаштовані в етапі 2.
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
dotnet build Copart.sln -m:1
$env:ASPNETCORE_ENVIRONMENT = 'Development'
docker compose up -d --wait postgres
dotnet run --project src/Api -- --urls http://localhost:5080
```

Зараз на `http://localhost:5080` працює лише хост ASP.NET Core. Контролери з
маршрутами `/vehicle-categories`, `/lots` і `/lots/{id}/images` з'являться в етапі 3.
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
У Development рядок міститься в `src/Api/appsettings.Development.json`.
Для іншого середовища або іншої БД передайте його через конфігурацію:

```powershell
$env:ConnectionStrings__Database = 'Host=localhost;Port=5432;Database=library;Username=library;Password=library_dev_only'
```

Зупинення зі збереженням даних:

```powershell
docker compose down
```

## План бібліотек і тестів

Уже додані LanguageExt.Core, Npgsql EF Core та EFCore.NamingConventions.
На наступних етапах будуть додані MediatR **12.x**, FluentValidation,
OpenAPI з UI, xUnit,
Microsoft.AspNetCore.Mvc.Testing, Testcontainers.PostgreSql та Shouldly.

В етапі 4 інтеграційні тести запускатимуть власний PostgreSQL-контейнер;
локальна БД з Compose їм не потрібна. Команда після реалізації тестів:

```powershell
dotnet test Copart.sln -m:1
```

До етапу 4 ця команда не підтверджує поведінку API, оскільки тестів ще немає.

## Persistence: етап 2

`CopartDbContext` реєструє окремі конфігурації через `ApplyConfigurationsFromAssembly`.
Таблиці й колонки мають snake_case; типізовані Id перетворюються на UUID.
DateTime з Kind.Local конвертується в UTC, Unspecified інтерпретується як UTC;
після читання Kind завжди UTC, nullable UpdatedAt підтримується автоматично.
`VehicleAttributes` зберігається через `OwnsOne(...).ToJson("attributes")` в jsonb.
Видалення лота каскадно видаляє її зв'язки та зображення; видалення категорії,
що використовується, блокується FK з Restrict.

Репозиторії відстежують зміни; query-сервіси використовують AsNoTracking.
Одиночні пошуки повертають Option. `IUnitOfWork` зберігає зміни та відкриває
транзакцію; commit/rollback залежно від Either буде реалізовано в обробнику
оновлення на етапі 3. Помилки AuctionLot/VehicleCategory визначено в Application.

`StubFileStorage` читає потік і відкидає байти; `StubEmailSendingService`
лише записує подію в лог. Це навмисні заглушки, не реальне сховище чи пошта.

Міграція `Initial` і snapshot закомічені. На старті API викликає MigrateAsync;
якщо БД недоступна, запуск завершується помилкою. Повторний запуск не створює
таблиці повторно. Для роботи CLI встановіть dotnet-ef 10.0.12 та передайте
ConnectionStrings__Database (навіть для генерації міграції):

```powershell
dotnet tool install --global dotnet-ef --version 10.0.12
dotnet ef migrations list --project src/Infrastructure
dotnet ef database update --project src/Infrastructure
```

## Git

Окремий репозиторій цього проєкту знаходиться в `library-final`.
Коміти мають Conventional Commits англійською; перед кожним виконується збірка.
Історія не переписується. Публікація етапу потребує доступної авторизації GitHub.
Реальні паролі й токени не зберігати в репозиторії; `.env` та локальні
`appsettings.*.Local.json` виключені з Git.

## Адаптація під Copart

Це навчальний каталог автомобільного аукціону: лот описує автомобіль,
категорія — його групу (наприклад, SUV, Sedan, Truck), а зображення — фото авто.
Приклад Title: `2021 Toyota Camry - lot 123456`; номер у заголовку дозволяє
розрізняти автомобілі однієї моделі за вимогою унікальності Title.
Характеристики: Make (марка), Model (модель), Year (рік), Mileage (пробіг у км).
Усі чотири поля nullable; Empty() створює порожній набір характеристик.
Ставки, платежі та інтеграція із зовнішнім сервісом Copart не входять до етапів 1–2.

Міграція `AdaptToCopart` перейменовує таблиці та ключі без видалення записів.
Стара `Initial` залишається в історії; чиста БД послідовно застосовує обидві.
Старі бібліотечні JSON-поля збережено як є: вони не перетворюються на вигадані
марку чи модель авто. Нові властивості таких записів читаються як null.
Після оновлення атрибутів лота EF записує автомобільні характеристики.

Назву локальної папки `library-final`, dev-БД, користувача та Docker volume
залишено для сумісності з уже створеним оточенням; тема коду й solution — Copart.
Етапи 3–4 ще не виконані.
