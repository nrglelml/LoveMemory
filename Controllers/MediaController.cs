using LoveMemory.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoveMemory.Controllers;

[Route("medya")]
public class MediaController : Controller
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;

    public MediaController(AppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    [HttpGet("fotograf/{id:int}")]
    public async Task<IActionResult> Fotograf(int id)
    {
        var photo = await _db.Photos.FindAsync(id);
        if (photo is null)
        {
            return NotFound();
        }

        if (!photo.IsPublic && User.Identity?.IsAuthenticated != true)
        {
            return Unauthorized();
        }

        var fullPath = Path.Combine(_env.ContentRootPath, "App_Data", "uploads", photo.FilePath);
        if (!System.IO.File.Exists(fullPath))
        {
            return NotFound();
        }

        return PhysicalFile(fullPath, GetContentType(fullPath));
    }

    private static string GetContentType(string path) => Path.GetExtension(path).ToLowerInvariant() switch
    {
        ".jpg" or ".jpeg" => "image/jpeg",
        ".png" => "image/png",
        ".webp" => "image/webp",
        ".gif" => "image/gif",
        _ => "application/octet-stream"
    };
}
