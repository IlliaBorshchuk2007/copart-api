# Copart Auction API

Навчальний фінальний проєкт: REST API каталогу автомобільних лотів у тематиці Copart на ASP.NET Core (.NET 10),
контролери та Clean Architecture.

## Стан реалізації

Реалізовано **етапи 1–4: Domain, Infrastructure, Application, API та інтеграційні тести**.
API автоматично застосовує міграції PostgreSQL й обслуговує категорії та лоти Copart.
Інтеграційні тести запускають ізольований PostgreSQL-контейнер через Testcontainers.

Усі етапи фінального проєкту виконані:

1. Каркас і Domain: реалізовано.
2. Infrastructure, контракти Application, EF Core, міграції та PostgreSQL: реалізовано.
3. Команди, валідація, транзакції, контролери, DTO, OpenAPI UI, CORS: реалізовано.
4. Інтеграційні тести з Testcontainers та фінальне оформлення: реалізовано.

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
Перевірка довжин, обов'язкових значень і порожніх Guid реалізована через FluentValidation.
Domain-фабрики очікують уже перевірені вхідні дані.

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

API доступний на `http://localhost:5080`. У Development відкрийте
`http://localhost:5080/swagger` для класичного Swagger UI або
`http://localhost:5080/scalar/v1` для Scalar; OpenAPI JSON: `/openapi/v1.json`.
У Production обидва маршрути документації вимкнені. Кореневий `/` відкриває демо-інтерфейс.

## Демо інтерфейс і аукціон

Локальна демо-сторінка доступна за `http://localhost:5080/`. У верхньому меню можна
перемкнути режим **Учасник аукціону** / **Адміністратор**. Адміністратор створює
категорії та лоти зі стартовою ціною, а учасник може поставити ставку. Кожен новий
лот активний 10 годин. Після дедлайну лот зі ставками має статус `Sold`, а без
ставок — `Removed`. Ставка зберігає ім'я учасника, суму і час; сума повинна бути
більшою за поточну ціну.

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
На етапі 3 додані MediatR **12.5.0**, FluentValidation і OpenAPI зі Scalar.
На етапі 4 додані xUnit, Microsoft.AspNetCore.Mvc.Testing,
Testcontainers.PostgreSql та Shouldly.

Інтеграційні тести запускають власний PostgreSQL-контейнер через Testcontainers;
локальна БД з Compose їм не потрібна. Потрібен запущений Docker:

```powershell
dotnet test Copart.sln -m:1
```

На чистій машині достатньо .NET SDK 10 і Docker: контейнер створюється й
видаляється автоматично. У проєкті перевірено 9 успішних інтеграційних тестів.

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
транзакцію; обробник оновлення робить commit на Right, rollback на Left або виняток. Помилки AuctionLot/VehicleCategory визначено в Application.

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
Історія не переписується. Публічний репозиторій: https://github.com/IlliaBorshchuk2007/copart-api .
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
Етапи 3–4 реалізовано.

## API: етап 3

| Метод | Маршрут | Результат |
| --- | --- | --- |
| POST | `/vehicle-categories` | Створення категорії, 201 |
| GET | `/vehicle-categories/{id}` | Категорія, 200 або 404 |
| GET | `/lots` | Список лотів із повними категоріями, 200 |
| POST | `/lots` | Створення лота та виклик сповіщення, 201 |
| PUT | `/lots` | Оновлення даних і пересинхронізація категорій, 200 |
| DELETE | `/lots/{id}` | Видалення з каскадами, 204 |
| POST | `/lots/{id}/images` | Multipart-фото (поле `File`), 201 |

Відповіді створення/оновлення лота містять `categoryIds`; список містить
`categories` з Id, назвою й датою створення. Domain-моделі не серіалізуються напряму.

Приклад створення категорії:

```json
{ "name": "SUV" }
```

Візьміть її `id` з відповіді та створіть лот:

```json
{
  "title": "2021 Toyota RAV4 - lot 123456",
  "description": "Front damage, repairable vehicle",
  "categoryIds": ["вставте-реальний-id-категорії"],
  "attributes": { "make": "Toyota", "model": "RAV4", "year": 2021, "mileage": 52000 }
}
```

Для PUT додайте `id` лота до такого самого об'єкта. `attributes` можна пропустити
або передати null: буде створено порожній value object. Для фото:

```powershell
curl.exe -X POST "http://localhost:5080/lots/LOT_ID/images" -F "File=@car.png"
```

Фото: непорожній файл до 10 MiB, розширення jpg/jpeg/png/webp/gif; шлях сховища
`{lotId}/{imageId}{extension}`. Перевірка розширення не є перевіркою вмісту зображення.
Поточне сховище є заглушкою: дані файлу відкидаються, шлях записується в лог,
а metadata зображення зберігається в БД. Заглушка сповіщення також лише логує подію.
Сповіщення викликається після збереження лота; при майбутній заміні на зовнішню
пошту збій доставки не відкочує вже створений лот (для надійної доставки потрібен outbox).

Правила: Name обов'язкове, до 255; Title 3–255; Description 3–500;
список categoryIds непорожній, кожен Guid не Empty. Унікальні Name/Title перевіряються
обробниками й індексами БД. Команди повертають Either, одиночні пошуки — Option.
Кожна команда має валідатор, який запускає MediatR pipeline.

HTTP: 400 з ValidationProblemDetails та `errors` для валідації/некоректного JSON;
409 для дублікатів; 404 для невідомого лота або категорій (`missingCategoryIds`);
500 для непередбаченої помилки без stack trace у відповіді. Деталі винятків — у логах.

Typed settings `Api:AllowedOrigins` визначають CORS. Development дозволяє
`http://localhost:3000` і `http://localhost:5173`; інші середовища за замовчуванням
не дозволяють cross-origin запити. Перевизначення: `Api__AllowedOrigins__0`.

Етап 3 перевірено HTTP-запитами на окремій тимчасовій PostgreSQL-БД:
успішні операції, 400/404/409, незмінність лота при невідомій категорії,
пересинхронізація зв'язків, каскади, multipart, логи сповіщення й файлового шляху,
CORS та доступність документації лише в Development. Тимчасову БД видалено.
Це перевірка реалізації; набір xUnit/Testcontainers належить до етапу 4.

## Тести: етап 4

`Tests.Common` містить `CopartWebApplicationFactory<Program>`: він запускає
PostgreSQL 17 у Testcontainers, підміняє сповіщення на in-memory double та
застосовує реальні EF Core міграції. Базовий клас дає HttpClient і CopartDbContext,
а перед кожним тестом очищує дані. `Tests.Data` має фабрики лотів і категорій.

Тести перевіряють створення, дублювання, валідацію й читання категорій; список,
створення, оновлення й видалення лотів; невідомі категорії; пересинхронізацію
зв'язків і rollback; каскадне видалення; завантаження зображення та 404 для
невідомого лота. Тест створення лота також перевіряє виклик test double сповіщення.

Перед публікацією перевірено `dotnet build Copart.sln` і `dotnet test`:
0 failed, 9 passed. Пошук шаблонів GitHub-токенів, AWS ключів і private keys
у відстежуваних файлах не знайшов секретів.
