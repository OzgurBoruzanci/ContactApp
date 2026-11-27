# ContactApp

A contact management web app built with ASP.NET Core MVC and Entity Framework Core.

## About
A small CRUD application for managing contacts, with a repository abstraction that has both an in-memory and an EF Core implementation.

## What's inside
- ASP.NET Core MVC (`HomeController`, `ContactsController`)
- Repository pattern (`iContactRepository`, `InMemoryContactRepository`, `EfContactRepository`)
- Entity Framework Core with SQLite (`ContactDbContext`) and seed data (`DbSeeder`)

## Tech
- .NET 9
- ASP.NET Core MVC
- Entity Framework Core 9
- SQLite

## Run it
```bash
dotnet run
```

---
Part of my work as a Unity / game developer · [Portfolio](https://ozgurboruzanci.github.io) · [GitHub](https://github.com/OzgurBoruzanci) · [LinkedIn](https://www.linkedin.com/in/%C3%B6zg%C3%BCr-boruzanc%C4%B1-188005226/)
