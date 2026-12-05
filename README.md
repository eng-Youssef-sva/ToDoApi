# ToDo List

[![Build](https://github.com/eng-Youssef-sva/ToDoApi/actions/workflows/build.yml/badge.svg)](https://github.com/eng-Youssef-sva/ToDoApi/actions/workflows/build.yml)
[![GitHub stars](https://img.shields.io/github/stars/eng-Youssef-sva/ToDoApi?style=flat-square)](https://github.com/eng-Youssef-sva/ToDoApi/stargazers)
[![.NET 11](https://img.shields.io/badge/.NET-11-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)

A clean, responsive task manager built with ASP.NET Core MVC and SQL Server. Add tasks, keep notes, track completion, and review or remove items from one simple interface.

## Features

- Create, view, edit, and delete tasks
- Track pending and completed work
- Add optional notes to each task
- Responsive layout for desktop and mobile screens
- Server-side validation for task titles and notes
- SQL Server persistence with Entity Framework Core migrations

## Built with

- ASP.NET Core MVC on .NET 11
- Entity Framework Core 11
- SQL Server
- Bootstrap 5 and Razor views

## Getting started

### Requirements

- .NET 11 SDK
- SQL Server (LocalDB, Express, or a full SQL Server instance)

### Run locally

1. Clone the repository and open its folder:

   ```powershell
   git clone https://github.com/eng-Youssef-sva/ToDoApi.git
   cd ToDoApi
   ```

2. Set `ConnectionStrings:DefaultConnection` in `appsettings.json` or provide it through an environment variable. The included default connection string uses the local SQL Server default instance with Windows authentication. For a different instance, in PowerShell set:

   ```powershell
   $env:ConnectionStrings__DefaultConnection = "Server=YOUR_SERVER;Database=ToDoApi;Trusted_Connection=True;TrustServerCertificate=True"
   ```

3. Install the Entity Framework command line tool if needed, apply the database migration, and start the app:

   ```powershell
   dotnet tool install --global dotnet-ef --version 11.0.0
   dotnet ef database update
   dotnet run
   ```

4. Open the local URL printed by `dotnet run`. The ToDo list is the home page.

> If `dotnet-ef` is already installed, skip the tool installation command. Make sure the configured SQL Server instance is running before applying migrations.

## Project structure

```text
Controllers/TodosController.cs   MVC actions for task CRUD
DataAccess/                      Entity Framework Core database context
Migrations/                      Database schema migrations
Models/                          Task entity and form validation models
Views/Todos/                     Razor pages for the ToDo experience
wwwroot/                         Styles, scripts, and vendor assets
.github/workflows/               Automated build on pushes and pull requests
```

## Contributing

Issues and pull requests are welcome. Please describe the change and include steps to reproduce or verify it.
