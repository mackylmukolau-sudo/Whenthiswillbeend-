using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TopMovies.Data;

namespace TopMovies.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;
    private readonly ILogger<HomeController> _logger;

    public HomeController(AppDbContext db, ILogger<HomeController> logger)
    {
        _db     = db;
        _logger = logger;
    }

    /// <summary>
    /// GET / — main page: top-10 movies from SQL Server, sorted by Rank.
    /// </summary>
    public async Task<IActionResult> Index()
    {
        var movies = await _db.Movies
            .OrderBy(m => m.Rank)
            .ToListAsync();

        _logger.LogInformation("Loaded {Count} movies from database.", movies.Count);
        return View(movies);
    }
}
