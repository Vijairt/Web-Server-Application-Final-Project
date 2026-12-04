# My Gaming World

An ASP.NET Core MVC website built with .NET 10 about my hobby of playing video games. It explores different ways to enjoy gaming and includes a database-backed list of games I play.

## Games I Play

- Hades
- Hollow Knight: Silksong
- Minecraft
- VALORANT
- Cyberpunk 2077
- Until Then
- Hollow Knight
- Rocket League

## Pages

- Home (`/`)
- About Gaming (`/Home/AboutGame`)
- About Me (`/Home/AboutMe`)
- Why I Enjoy Gaming (`/Home/WhyDifferent`)
- Video Game Genres (`/Home/Genres`)
- Gaming Experiences (`/Home/PlayerReactions`)
- Game Library (`/Hobby`)

## Tech

- ASP.NET Core MVC, .NET 10
- Entity Framework Core with SQL Server LocalDB
- Bootstrap and jQuery (in `wwwroot/lib`)

## Run Locally

Restore packages and create/update the LocalDB database:

```powershell
dotnet restore "Web Server Application Final Project\Web Server Application Final Project.csproj"
dotnet ef database update --project "Web Server Application Final Project\Web Server Application Final Project.csproj"
```

Start the website:

```powershell
dotnet run --project "Web Server Application Final Project\Web Server Application Final Project.csproj"
```

The connection string targets `(localdb)\MSSQLLocalDB`. Alternatively, open `Web Server Application Final Project.slnx` in Visual Studio and press F5.
