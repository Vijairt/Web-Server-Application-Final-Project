# My Gaming World

This repository contains a gaming website in two forms: a static demo hosted on GitHub Pages and the full ASP.NET Core MVC application with a LocalDB-backed game library.

## GitHub Pages Demo

Open the static website at <https://vijairt.github.io/Web-Server-Application-Final-Project/>. Its pages are plain HTML and CSS so GitHub Pages can serve them. The Game Library on Pages is a static snapshot; GitHub Pages cannot run the MVC application or connect to LocalDB.

- [Home](index.html)
- [About gaming](about-gaming.html)
- [About me](about-me.html)
- [Why I play](why-gaming.html)
- [Genres](genres.html)
- [Gaming experiences](experiences.html)
- [Game library](library.html)

## Games I Play

- Hades
- Hollow Knight: Silksong
- Minecraft
- VALORANT
- Cyberpunk 2077
- Until Then
- Hollow Knight
- Rocket League
- The Legend of Zelda: Breath of the Wild

## Full ASP.NET MVC Application

The .NET 10 application uses Entity Framework Core and SQL Server LocalDB. Its database-backed game library tracks genre, platform, status, optional 1–5 star rating, and review. Hades is completed and rated five stars; Silksong is featured this month and rated five stars; Breath of the Wild is currently being played.

### Run Locally

Restore packages and create/update the LocalDB database:

```powershell
dotnet restore "Web Server Application Final Project\Web Server Application Final Project.csproj"
dotnet ef database update --project "Web Server Application Final Project\Web Server Application Final Project.csproj" --startup-project "Web Server Application Final Project\Web Server Application Final Project.csproj"
```

Start the website:

```powershell
dotnet run --project "Web Server Application Final Project\Web Server Application Final Project.csproj"
```

The connection string targets `(localdb)\MSSQLLocalDB`. Alternatively, open `Web Server Application Final Project.slnx` in Visual Studio and press F5.
