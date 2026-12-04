# My Gaming World

A personal gaming website available as a static GitHub Pages demo and as a database-backed ASP.NET Core MVC application. The site covers gaming history, personal gaming interests, genres, memorable experiences, and a game library.

## Live Demo

**GitHub Pages:** <https://vijairt.github.io/Web-Server-Application-Final-Project/>

The Pages version uses plain HTML, CSS, and JavaScript. It includes a responsive multi-page site and a game library with client-side status filters. Its library is a static snapshot maintained in `library.html`; GitHub Pages cannot run the MVC application or connect to LocalDB.

- [Home](index.html) - current and featured games
- [About gaming](about-gaming.html) - gaming history and how games are made
- [About me](about-me.html) - personal gaming interests and game list
- [Why I play](why-gaming.html) - reasons gaming is an enjoyable hobby
- [Genres](genres.html) - favorite genres and examples
- [Gaming experiences](experiences.html) - memorable styles and moments of play
- [Game library](library.html) - game catalogue with status filters

## Features

### Static GitHub Pages site

- Home page highlights the game currently being played and monthly featured game.
- Library shows each game's genre, platform, status, star rating, and short review.
- Client-side filters for currently playing, played, completed, and backlog.

### ASP.NET Core MVC application

- Targets **.NET 10** and uses Entity Framework Core with SQL Server LocalDB.
- Database-backed game library with normalized genre records and EF Core migrations.
- Game fields include title, genre, platform, status, optional 1-5 star rating, featured flag, and review.
- Home page loads the currently playing and featured game from the database.

## Game Library

| Game | Genre | Status | Rating |
| --- | --- | --- | --- |
| Hades | Action roguelike | Completed | 5/5 |
| Hollow Knight: Silksong | Metroidvania | Played; featured this month | 5/5 |
| Minecraft | Sandbox | Played | 4/5 |
| VALORANT | Tactical shooter | Played | 2/5 |
| Cyberpunk 2077 | Action RPG | Played | 4/5 |
| Until Then | Narrative adventure | Played | 4/5 |
| Hollow Knight | Metroidvania | Played | 4/5 |
| Rocket League | Sports | Played | 3/5 |
| The Legend of Zelda: Breath of the Wild | Action-adventure | Currently playing | 4/5 |

Ratings are personal opinions. Platform is shown as "Not specified" where details have not been provided.

## Run the ASP.NET Core Application Locally

### Requirements

- .NET 10 SDK
- SQL Server LocalDB (available with Visual Studio when the LocalDB component is selected)
- Entity Framework Core CLI (`dotnet-ef`)

Install the EF CLI tool if needed:

```powershell
dotnet tool install --global dotnet-ef
```

Restore dependencies, apply migrations to create or update the database, and run the web app from the repository root:

```powershell
dotnet restore "Web Server Application Final Project\Web Server Application Final Project.csproj"
dotnet ef database update --project "Web Server Application Final Project\Web Server Application Final Project.csproj" --startup-project "Web Server Application Final Project\Web Server Application Final Project.csproj"
dotnet run --project "Web Server Application Final Project\Web Server Application Final Project.csproj"
```

Open the local address printed by `dotnet run`. The `GamingDatabase` connection string in `Web Server Application Final Project/appsettings.json` targets `(localdb)\MSSQLLocalDB` and the `GamingHobbyDb` database. You can also open `Web Server Application Final Project.slnx` in Visual Studio and run the project with **F5**.

## Repository Layout

```text
.
├── index.html, about-*.html, why-gaming.html, genres.html,
│   experiences.html, library.html, styles.css   # Static GitHub Pages site
├── README.md
└── Web Server Application Final Project/
    ├── Controllers/                              # MVC routes
    ├── Data/                                     # EF Core context and seed data
    ├── Migrations/                               # Database schema history
    ├── Models/                                   # Game, genre, and view models
    └── Views/                                    # MVC Razor views
```

## Updating the Project

- Update the static files at the repository root for the GitHub Pages demo.
- Update the matching Razor views under `Web Server Application Final Project/Views/` for the MVC app.
- Keep both versions consistent when changing shared page content or library records.
- For EF model or seed-data changes, create a **new forward migration** and apply it:

```powershell
dotnet ef migrations add MigrationName --project "Web Server Application Final Project\Web Server Application Final Project.csproj"
dotnet ef database update --project "Web Server Application Final Project\Web Server Application Final Project.csproj" --startup-project "Web Server Application Final Project\Web Server Application Final Project.csproj"
