using LoveMemory.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoveMemory.Controllers.Api;

[Authorize]
[Route("api/places")]
public class PlacesApiController : Controller
{
    private readonly AppDbContext _db;

    public PlacesApiController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var places = await _db.Places
            .OrderBy(p => p.VisitDate)
            .Select(p => new
            {
                id = p.Id,
                name = p.Name,
                latitude = p.Latitude,
                longitude = p.Longitude,
                emoji = p.Emoji,
                visitDate = p.VisitDate,
                photoCount = p.Photos.Count,
                coverPhotoId = p.Photos
                    .OrderBy(ph => ph.SortOrder)
                    .Select(ph => (int?)ph.Id)
                    .FirstOrDefault()
            })
            .ToListAsync();

        return Json(places.Select(p => new
        {
            p.id,
            p.name,
            p.latitude,
            p.longitude,
            p.emoji,
            p.visitDate,
            p.photoCount,
            coverUrl = p.coverPhotoId is int photoId ? $"/medya/fotograf/{photoId}" : null
        }));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Detail(int id)
    {
        var place = await _db.Places
            .Include(p => p.Photos)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (place is null)
        {
            return NotFound();
        }

        return Json(new
        {
            id = place.Id,
            name = place.Name,
            emoji = place.Emoji,
            visitDate = place.VisitDate,
            note = place.Note,
            photos = place.Photos
                .OrderBy(ph => ph.SortOrder)
                .Select(ph => new { id = ph.Id, url = $"/medya/fotograf/{ph.Id}", caption = ph.Caption })
        });
    }
}
