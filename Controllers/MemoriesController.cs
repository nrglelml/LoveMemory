using LoveMemory.Data;
using LoveMemory.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoveMemory.Controllers;

[Authorize]
[Route("anilar")]
public class MemoriesController : Controller
{
    private readonly AppDbContext _db;

    public MemoriesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var settings = await _db.Settings.FirstOrDefaultAsync();
        ViewBag.SiteTitle = settings?.SiteTitle ?? "Anılarımız";
        ViewBag.CoupleNames = settings?.CoupleNames;

        if (settings is not null && settings.RelationshipStartDate != default)
        {
            var bugun = DateOnly.FromDateTime(IstanbulClock.Now);
            ViewBag.DaysTogether = Math.Max(0, bugun.DayNumber - settings.RelationshipStartDate.DayNumber);
        }

        return View();
    }
}
