# Rira To-Do List API

یک **RESTful API** برای مدیریت لیست وظایف (To-Do List) با استفاده از **ASP.NET Core**، **Entity Framework Core** و **SQL Server** که برای تسک فنی موقعیت **Junior Back End Specialist** شرکت **ریرا** پیاده‌سازی شده است.

## ویژگی‌ها

- پیاده‌سازی کامل عملیات **CRUD** روی وظایف
- اعتبارسنجی ورودی‌ها با **DataAnnotations** و **IValidatableObject** (جلوگیری از ثبت تاریخ سررسید در گذشته هنگام ایجاد وظیفه)
- استفاده از برنامه‌نویسی همروند (**`async/await`**) همراه با **`CancellationToken`** در تمامی لایه‌ها
- استفاده از **`AsNoTracking()`** در کوئری‌های فقط-خواندنی برای بهبود عملکرد EF Core
- مدیریت خطای سراسری با **`IExceptionHandler`** و خروجی استاندارد **`ProblemDetails` (RFC 7807)**
- فعال‌سازی مستندات **OpenAPI** در محیط Development
- جداسازی مدل دیتابیس (**Entity**) از قرارداد API (**DTOs**)

## معماری و تصمیم‌های طراحی

برای این پروژه از **معماری لایه‌ای تک‌پروژه‌ای (Single-Project Layered Architecture)** استفاده شده است. به‌دلیل کوچک بودن اسکوپ پروژه (یک موجودیت و ۵ اندپوینت)، این انتخاب تعادل مناسبی بین **تفکیک مسئولیت‌ها (Separation of Concerns)**، خوانایی، قابلیت تست و جلوگیری از پیچیدگی بی‌مورد (Over-Engineering) ایجاد می‌کند.

- **نام‌گذاری `TaskItem`:** برای جلوگیری از تداخل نام با `System.Threading.Tasks.Task` در C#، نام Entity روی `TaskItem` گذاشته شده و در تنظیمات EF Core به جدول `Tasks` نگاشت شده است.
- **DTOهای مجزا:** `CreateTaskRequest`، `UpdateTaskRequest` و `TaskResponse` (به‌صورت `record`) از مدل دیتابیس جدا شده‌اند.
- **قانون `DueDate` در ویرایش:** در `UpdateTaskRequest` عمداً محدودیت «در گذشته نبودن تاریخ» اعمال نشده تا امکان ویرایش یا تکمیل وظایف عقب‌افتاده (Overdue) وجود داشته باشد.
- **پیکربندی دیتابیس با Fluent API:** تنظیمات جدول در کلاس جداگانه `TaskItemConfiguration` نگهداری شده تا Entity اصلی تمیز بماند.

## ساختار پروژه

```text
RiraTodoApi/
├── Controllers/
│   └── TasksController.cs
├── Services/
│   ├── ITaskService.cs
│   └── TaskService.cs
├── Repositories/
│   ├── ITaskRepository.cs
│   └── TaskRepository.cs
├── Data/
│   ├── AppDbContext.cs
│   └── Configurations/
│       └── TaskItemConfiguration.cs
├── Models/
│   ├── Entities/
│   │   └── TaskItem.cs
│   └── DTOs/
│       ├── CreateTaskRequest.cs
│       ├── UpdateTaskRequest.cs
│       └── TaskResponse.cs
├── Middleware/
│   └── GlobalExceptionHandler.cs
├── Migrations/
├── appsettings.json
├── Program.cs
└── RiraTodoApi.http
```

## پیش‌نیازها

- **.NET SDK 10.0**
- **SQL Server** (یا SQL Server LocalDB / Express)
- Visual Studio 2022/2026 یا .NET CLI

## نحوه راه‌اندازی و اجرا

1. دریافت پروژه (Clone):
   ```bash
   git clone <REPOSITORY_URL>
   cd RiraTodoTask
   ```

2. تنظیم **Connection String** در فایل `RiraTodoApi/appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Data Source=.;Database=RiraTodoDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;"
   }
   ```
   *(مقدار `Data Source` را مطابق نام Instance خودت در SQL Server تنظیم کن.)*

3. اعمال Migration و ساخت دیتابیس:
   - در **Package Manager Console** (Visual Studio):
     ```powershell
     Update-Database
     ```
   - یا با **.NET CLI**:
     ```bash
     dotnet ef database update --project RiraTodoApi
     ```

4. اجرای پروژه:
   ```bash
   dotnet run --project RiraTodoApi
   ```
   یا با فشردن `Ctrl + F5` در Visual Studio.

## اندپوینت‌های API

| متد | مسیر | توضیح | کدهای وضعیت HTTP |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/tasks` | دریافت لیست همه وظایف | `200 OK` |
| `GET` | `/api/tasks/{id}` | دریافت جزئیات یک وظیفه با شناسه `Guid` | `200 OK`, `404 Not Found` |
| `POST` | `/api/tasks` | ایجاد وظیفه جدید | `201 Created`, `400 Bad Request` |
| `PUT` | `/api/tasks/{id}` | به‌روزرسانی وظیفه موجود | `200 OK`, `400 Bad Request`, `404 Not Found` |
| `DELETE` | `/api/tasks/{id}` | حذف وظیفه | `204 No Content`, `404 Not Found` |

## تست API

فایل **`RiraTodoApi.http`** در داخل پروژه شامل نمونه‌درخواست‌ها برای تست هر ۵ اندپوینت به‌همراه سناریوهای خطای `400 Bad Request` و `404 Not Found` است. کافی است مقدار `@baseUrl` را با پورت محلی پروژه هماهنگ کنی و روی **`Send request`** کلیک کنی.

## منابع (References)

- [ASP.NET Core Web API Documentation (Microsoft Learn)](https://learn.microsoft.com/aspnet/core/web-api/)
- [Entity Framework Core Documentation (Microsoft Learn)](https://learn.microsoft.com/ef/core/)
- [Handle errors in ASP.NET Core APIs with IExceptionHandler and ProblemDetails](https://learn.microsoft.com/aspnet/core/fundamentals/error-handling)
- [RESTful API Design Best Practices](https://learn.microsoft.com/azure/architecture/best-practices/api-design)