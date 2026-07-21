# GameLibrary

A full-stack web application for managing a game catalogue, built with **ASP.NET Core MVC** and **Entity Framework Core**.

## Features

- Full **CRUD** for games, with genres and developers as related entities
- **Search** by title or developer, **filtering** by genre, and **sorting** by title, release year or rating
- **Favourites** list persisted with session state
- Server-side **model validation** and **anti-forgery** protection on all forms
- Clean architecture: **repository pattern** behind an interface, wired up with **dependency injection**

## Tech stack

- C# / ASP.NET Core MVC (.NET 8)
- Entity Framework Core (code-first migrations)
- SQLite
- Razor views + Bootstrap

## Architecture

The app separates concerns across layers:

- `Controllers/` — request handling (Games, Favorites, Home)
- `Models/` — domain entities (Game, Genre, Developer)
- `Data/` — `GameLibraryContext`, the `IGameRepository` abstraction and its EF Core implementation
- `Views/` — Razor views and shared partials
- `Migrations/` — EF Core code-first migrations

Data access goes through `IGameRepository`, so the controllers never touch the `DbContext` directly. This keeps the controllers thin and makes the data layer easy to swap or test.

## Getting started

```bash
git clone https://github.com/Murzillke/GameLibrary.git
cd GameLibrary/GameLibrary
dotnet restore
dotnet ef database update   # applies migrations, creates the SQLite database
dotnet run
```

Then open the URL printed in the console (e.g. `https://localhost:5001`).

## Notes

Built as a personal project to practise full-stack development with the .NET ecosystem.
