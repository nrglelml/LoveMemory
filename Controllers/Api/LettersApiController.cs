using LoveMemory.Data;
using LoveMemory.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoveMemory.Controllers.Api;

[Authorize]
[Route("api/letters")]
public class LettersApiController : Controller
{
    private readonly AppDbContext _db;

    public LettersApiController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var simdi = IstanbulClock.Now;
        var letters = await _db.Letters.OrderByDescending(l => l.OpenDate).ToListAsync();

        var sonuc = letters.Select(l => new
        {
            id = l.Id,
            title = l.Title,
            openDate = l.OpenDate,
            isLocked = l.OpenDate > simdi
        });

        return Json(sonuc);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Detail(int id)
    {
        var letter = await _db.Letters.FindAsync(id);
        if (letter is null)
        {
            return NotFound();
        }

        if (letter.OpenDate > IstanbulClock.Now)
        {
            return StatusCode(403);
        }

        return Json(new
        {
            id = letter.Id,
            title = letter.Title,
            content = letter.Content,
            openDate = letter.OpenDate
        });
    }
}
