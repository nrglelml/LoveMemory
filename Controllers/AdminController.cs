using LoveMemory.Data;
using LoveMemory.Models;
using LoveMemory.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoveMemory.Controllers;

[Authorize(Roles = "Admin")]
[Route("admin")]
public class AdminController : Controller
{
    private readonly AppDbContext _db;

    public AdminController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var now = IstanbulClock.Now;
        var today = DateOnly.FromDateTime(now);
        var settings = await _db.Settings.FirstOrDefaultAsync();

        var model = new AdminDashboardViewModel
        {
            CoupleNames = settings?.CoupleNames ?? string.Empty,
            DaysTogether = settings is null || settings.RelationshipStartDate == default
                ? null
                : Math.Max(0, today.DayNumber - settings.RelationshipStartDate.DayNumber),
            PlaceCount = await _db.Places.CountAsync(),
            PhotoCount = await _db.Photos.CountAsync(),
            PublicPhotoCount = await _db.Photos.CountAsync(p => p.IsPublic),
            SongCount = await _db.Songs.CountAsync(),
            LetterCount = await _db.Letters.CountAsync(),
            LockedLetterCount = await _db.Letters.CountAsync(l => l.OpenDate > now),
            SpecialDateCount = await _db.SpecialDates.CountAsync(),
            RecentPlaces = await _db.Places
                .Include(p => p.Photos)
                .OrderByDescending(p => p.CreatedAt)
                .Take(4)
                .ToListAsync()
        };

        var specialDates = await _db.SpecialDates.ToListAsync();
        model.UpcomingDates = specialDates
            .Select(d =>
            {
                var next = d.Date;
                if (d.RepeatsYearly)
                {
                    next = SafeDate(today.Year, d.Date.Month, d.Date.Day);
                    if (next < today)
                    {
                        next = SafeDate(today.Year + 1, d.Date.Month, d.Date.Day);
                    }
                }
                return new AdminDashboardViewModel.UpcomingDate(d.Name, d.Emoji, next, next.DayNumber - today.DayNumber);
            })
            .Where(d => d.DaysLeft >= 0)
            .OrderBy(d => d.DaysLeft)
            .Take(3)
            .ToList();

        return View(model);
    }

    // 29 Şubat gibi tarihler artık yıl olmayan yıllarda 28 Şubat'a düşer
    private static DateOnly SafeDate(int year, int month, int day) =>
        new(year, month, Math.Min(day, DateTime.DaysInMonth(year, month)));
}
