using LoveMemory.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoveMemory.Controllers.Api;

[Authorize]
[Route("api/songs")]
public class SongsApiController : Controller
{
    private readonly AppDbContext _db;

    public SongsApiController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var songs = await _db.Songs
            .OrderBy(s => s.SortOrder)
            .Select(s => new
            {
                id = s.Id,
                title = s.Title,
                artist = s.Artist,
                note = s.Note,
                url = $"/medya/sarki/{s.Id}"
            })
            .ToListAsync();

        return Json(songs);
    }
}
