using LoveMemory.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoveMemory.Controllers.Api;

[Authorize]
[Route("api/photos")]
public class PhotosApiController : Controller
{
    private readonly AppDbContext _db;

    public PhotosApiController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var photos = await _db.Photos
            .Include(p => p.Place)
            .OrderBy(p => p.SortOrder)
            .Select(p => new
            {
                id = p.Id,
                url = $"/medya/fotograf/{p.Id}",
                caption = p.Caption,
                placeName = p.Place != null ? p.Place.Name : null
            })
            .ToListAsync();

        return Json(photos);
    }
}
