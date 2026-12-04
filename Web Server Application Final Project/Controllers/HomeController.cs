using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using Web_Server_Application_Final_Project.Data;
using Web_Server_Application_Final_Project.Models;

namespace Web_Server_Application_Final_Project.Controllers
{
    public class HomeController(SomaDbContext dbContext) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var games = await dbContext.Games
                .AsNoTracking()
                .Include(game => game.Genre)
                .ToListAsync();

            return View(new HomePageViewModel
            {
                CurrentGame = games.SingleOrDefault(game => game.Status == "Currently playing"),
                FeaturedGame = games.SingleOrDefault(game => game.IsFeatured)
            });
        }

        public IActionResult AboutGame()
        {
            return View();
        }

        public IActionResult AboutMe()
        {
            return View();
        }

        public IActionResult WhyDifferent()
        {
            return View();
        }

        public IActionResult PlayerReactions()
        {
            return View();
        }

        public IActionResult Genres()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
