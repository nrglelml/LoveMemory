using LoveMemory.Data;
using LoveMemory.Models;
using LoveMemory.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoveMemory.Controllers.Api;

[Authorize]
[Route("api/special-dates")]
public class SpecialDatesApiController : Controller
{
    private readonly AppDbContext _db;

    public SpecialDatesApiController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var settings = await _db.Settings.FirstOrDefaultAsync();
        var specialDates = await _db.SpecialDates.OrderBy(s => s.Date).ToListAsync();
        var bugun = DateOnly.FromDateTime(IstanbulClock.Now.Date);

        var sonuc = specialDates.Select(s => new
        {
            id = s.Id,
            name = s.Name,
            emoji = s.Emoji,
            date = s.Date,
            repeatsYearly = s.RepeatsYearly,
            nextOccurrence = SonrakiTarih(s, bugun)
        });

        return Json(new
        {
            relationshipStartDate = settings?.RelationshipStartDate,
            specialDates = sonuc
        });
    }

    private static DateOnly SonrakiTarih(SpecialDate specialDate, DateOnly bugun)
    {
        if (!specialDate.RepeatsYearly)
        {
            return specialDate.Date;
        }

        var buYil = GuvenliTarih(bugun.Year, specialDate.Date.Month, specialDate.Date.Day);
        return buYil >= bugun ? buYil : GuvenliTarih(bugun.Year + 1, specialDate.Date.Month, specialDate.Date.Day);
    }

    private static DateOnly GuvenliTarih(int yil, int ay, int gun)
    {
        try
        {
            return new DateOnly(yil, ay, gun);
        }
        catch (ArgumentOutOfRangeException)
        {
            // 29 Şubat gibi artık yıl günleri için
            return new DateOnly(yil, ay, 28);
        }
    }
}
