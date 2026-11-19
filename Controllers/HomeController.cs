using System.Diagnostics;
using LoveMemory.Data;
using LoveMemory.Services;
using LoveMemory.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoveMemory.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _db;

        public HomeController(ILogger<HomeController> logger, AppDbContext db)
        {
            _logger = logger;
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var settings = await _db.Settings.FirstOrDefaultAsync();
            var publicPhotos = await _db.Photos
                .Where(p => p.IsPublic)
                .OrderBy(p => p.SortOrder)
                .ToListAsync();

            var model = new HomeIndexViewModel
            {
                SiteTitle = settings?.SiteTitle ?? "Anı Haritası",
                CoupleNames = settings?.CoupleNames ?? string.Empty,
                RelationshipStartDate = settings is null || settings.RelationshipStartDate == default
                    ? null
                    : settings.RelationshipStartDate,
                DaysTogether = settings is null || settings.RelationshipStartDate == default
                    ? 0
                    : Math.Max(0, DateOnly.FromDateTime(IstanbulClock.Now).DayNumber - settings.RelationshipStartDate.DayNumber),
                PublicPhotos = publicPhotos
            };

            return View(model);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
