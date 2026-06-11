# Task Management System

პროექტი არის დავალებების მართვის სისტემა, რომელიც აგებულია ASP.NET Core Web API-ზე.

## რა შეიძლება ამ სისტემით?

- მომხმარებლების მართვა
- პროექტების შექმნა და მართვა
- ამოცანების შექმნა და პროექტებზე მიბმა
- კომენტარების დამატება ამოცანებზე

## გამოყენებული ტექნოლოგიები

- **ASP.NET Core Web API** - API-ის საფუძველი
- **Entity Framework Core** - მონაცემთა ბაზასთან მუშაობა
- **SQL Server** - მონაცემთა ბაზა
- **AutoMapper** - ობიექტების გარდაქმნა
- **FluentValidation** - მონაცემების ვალიდაცია
- **xUnit + Moq** - Unit ტესტები
- **Swagger** - API დოკუმენტაცია

## პროექტის სტრუქტურა
TaskManagement/
├── TaskManagement.API/            # Controllers, Validators, Middleware
├── TaskManagement.Core/           # Entities, DTOs, Interfaces, Services
├── TaskManagement.Infrastructure/ # DbContext, Repositories
└── TaskManagement.Tests/          # Unit Tests

## პროექტის გაშვება

### საჭირო პროგრამები
- .NET 8 SDK
- SQL Server ან LocalDB

### ნაბიჯები

**1. პროექტის ჩამოტვირთვა**
```bash
git clone https://github.com/შენი_სახელი/TaskManagement.git
cd TaskManagement
```

**2. მონაცემთა ბაზის შექმნა**
```bash
dotnet ef database update --project TaskManagement.Infrastructure --startup-project TaskManagement.API
```

**3. პროექტის გაშვება**
```bash
cd TaskManagement.API
dotnet run
```

**4. Swagger-ის გახსნა ბრაუზერში**