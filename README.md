# HelpDeskMini

Учебен проект по Интернет програмиране – РПП, 12. клас. Приложението е разработено с ASP.NET Core MVC, Entity Framework Core и SQL Server. Организацията следва учебния пример SchoolLibraryMini, като моделите са съобразени с темата „Заявки за техническа помощ“.

## Етап 1. Модели / ентитита

Основният обект е `HelpRequest`. Всяка заявка съдържа заглавие, кабинет, описание, приоритет и статус. За да има пример за релации и навигационни свойства, са добавени и поддържащите ентитита `Department` и `Technician`. Една заявка може да бъде свързана с отдел и отговорен техник; тези връзки са незадължителни. Няма потребителски профили, регистрация или вход.

## Етап 2. База данни с Code First и миграции

- `AppDbContext` съдържа `DbSet<HelpRequest>`, `DbSet<Department>` и `DbSet<Technician>`.
- Fluent API описва първичните ключове, уникалното име на отдел и връзките към заявка.
- Използва се SQL Server LocalDB.
- Началната миграция е в `HelpDeskMini.Data/Migrations`.

### Създаване на базата

1. Отвори `HelpDeskMini.sln` във Visual Studio.
2. Изчакай NuGet пакетите да се възстановят.
3. Избери `HelpDeskMini.Web` като Startup Project.
4. Отвори Tools → NuGet Package Manager → Package Manager Console.
5. Избери `HelpDeskMini.Data` като Default project.
6. Изпълни:

```powershell
Update-Database -Project HelpDeskMini.Data -StartupProject HelpDeskMini.Web
```

Връзката е към `(localdb)\MSSQLLocalDB` и база `HelpDeskMiniDb_Presiana`. Използвано е отделно име на база, за да не се опитва приложението да отваря старата `HelpDeskMiniDb`, от която е възникнала грешката за вход. Ако LocalDB не е инсталиран, инсталирай SQL Server Express LocalDB или промени connection string към налична SQL Server инстанция.

## Етап 3. Добавяне и показване на данни

Контролерът подава данните към Razor изгледите. `Index` използва LINQ заявка през сервизния слой и показва записите в HTML таблица. Формулярите позволяват добавяне и редактиране на заявка.

## Етап 4. Сервизен слой

- `HelpDeskMini.Services` съдържа `IHelpRequestService` и `HelpRequestService`.
- Сървисът използва `AppDbContext` от Data проекта.
- Контролерът извиква интерфейса чрез constructor injection.
- В `Program.cs` услугата се регистрира с `AddScoped`.

## Етап 5. Модели за пренос на данни и модели за формуляри (DTO и ViewModel)

- В `HelpDeskMini.Services/DTOs/Requests` е създаден `RequestsIndexDto` с `Id`, `Title`, `Cabinet`, `Priority`, `Status`, `DepartmentName` и `TechnicianName`, както и `SelectOptionDto` в `HelpDeskMini.Services/DTOs/Common`.
- `IHelpRequestService.GetAllAsync` и реализацията в `HelpRequestService` връщат `Task<List<RequestsIndexDto>>`, като използват LINQ `Select` за извличане само на необходимите полета (вкл. името на отдела и техника).
- В `HelpDeskMini.Web/Models/Requests` е създаден `RequestsIndexViewModel` с колекция `Requests`, `Search` и `Status`.
- `_ViewImports.cshtml` и `Views/Requests/Index.cshtml` са обновени да използват `RequestsIndexViewModel`, да показват идентификатора (`#`) и полетата на заявката, както и съобщение при празен списък.

## Етап 6. Създаване на записи с DTO и ViewModel, валидация и AutoMapper

- В `HelpDeskMini.Web/Models/Requests` е създаден `RequestsCreateViewModel` с атрибути за валидация (`Required`, `StringLength`, `MaxLength`, `Range`, `RegularExpression`, `Display`) и собствен сървърен атрибут `MinimumWordsAttribute` в `HelpDeskMini.Web/Validation/RequestValidations`.
- В `HelpDeskMini.Services/DTOs/Requests` е създаден `RequestsCreateDto`, а `IHelpRequestService` предоставя `CreateAsync(RequestsCreateDto)` и проверка в базата `ExistsActiveRequestAsync(string title, string cabinet)`.
- В `HelpDeskMini.Web/Mappings/WebProfile.cs` е конфигуриран AutoMapper профил (`CreateMap<RequestsCreateDto, RequestsCreateViewModel>().ReverseMap()`), регистриран чрез `AddAutoMapper` в `Program.cs` и инжектиран чрез `IMapper` в `RequestsController`.
- В `Program.cs` е активирана глобалната CSRF защита с `AutoValidateAntiforgeryTokenAttribute`, а `Views/Requests/Create.cshtml` използва `asp-for`, `asp-validation-for`, `asp-validation-summary="ModelOnly"` и `_ValidationScriptsPartial`.

### Зависимости между проектите

| Проект | Зависи от | Предназначение |
|---|---|---|
| `HelpDeskMini.Web` | `HelpDeskMini.Services` и `HelpDeskMini.Data` | MVC контролери, изгледи и регистрация на DbContext |
| `HelpDeskMini.Services` | `HelpDeskMini.Data` | Бизнес операции и достъп до ентитита/контекста |
| `HelpDeskMini.Data` | Нито един от другите проекти | Ентитита, DbContext и миграции |

## Функционалности

- Списък и подробности за заявка
- Добавяне, редактиране и изтриване
- Търсене по заглавие
- Филтриране по статус
- Приоритети: „Нисък“, „Среден“, „Висок“
- Статуси: „Нова“, „В процес“, „Решена“
- Незадължителен избор на отдел и отговорен техник
- Валидация на задължителните полета и допустимите стойности

## Стартиране

След `Update-Database` натисни F5. Примерните отдели и техници се добавят от миграцията и могат да се избират във формуляра.

## GitHub

След проверка на всеки етап публикувай работещата версия с описателен commit, например `Add entities and relationships`, `Add SQL Server initial migration` или `Implement HelpRequest service layer`.
