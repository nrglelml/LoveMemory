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

    [HttpGet("sarki/{id:int}")]
    public async Task<IActionResult> Sarki(int id)
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return Unauthorized();
        }

        var song = await _db.Songs.FindAsync(id);
        if (song is null)
        {
            return NotFound();
        }

        var fullPath = Path.Combine(_env.ContentRootPath, "App_Data", "uploads", song.FilePath);
        if (!System.IO.File.Exists(fullPath))
        {
            return NotFound();
        }

        return PhysicalFile(fullPath, GetAudioContentType(fullPath), enableRangeProcessing: true);
    }

    private static string GetContentType(string path) => Path.GetExtension(path).ToLowerInvariant() switch
    {
        ".jpg" or ".jpeg" => "image/jpeg",
        ".png" => "image/png",
        ".webp" => "image/webp",
        ".gif" => "image/gif",
        _ => "application/octet-stream"
    };

    private static string GetAudioContentType(string path) => Path.GetExtension(path).ToLowerInvariant() switch
    {
        ".mp3" => "audio/mpeg",
        ".m4a" => "audio/mp4",
        ".ogg" => "audio/ogg",
        _ => "application/octet-stream"
    };
}
