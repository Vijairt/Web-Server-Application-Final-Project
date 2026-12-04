using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Web_Server_Application_Final_Project.Data;

namespace Web_Server_Application_Final_Project.Controllers;

public class HobbyController(SomaDbContext dbContext) : Controller
{
    public async Task<IActionResult> Index()
    {
        var games = await dbContext.Games
            .AsNoTracking()
            .Include(game => game.Genre)
            .OrderBy(game => game.Title)
            .ToListAsync();

        return View(games);
    }
}
