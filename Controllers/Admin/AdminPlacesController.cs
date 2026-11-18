using LoveMemory.Data;
using LoveMemory.Models;
using LoveMemory.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoveMemory.Controllers.Admin;

[Authorize(Roles = "Admin")]
[Route("admin/yerler")]
public class AdminPlacesController : Controller
{
    private readonly AppDbContext _db;
    private readonly FileUploadService _fileUploadService;

    public AdminPlacesController(AppDbContext db, FileUploadService fileUploadService)
    {
        _db = db;
        _fileUploadService = fileUploadService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var places = await _db.Places
            .Include(p => p.Photos)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
        return View(places);
    }

    [HttpGet("yeni")]
    public IActionResult Create() => View("Form", new PlaceFormViewModel());

    [HttpPost("yeni")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PlaceFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var place = new Place
        {
            Name = model.Name,
            Latitude = model.Latitude,
            Longitude = model.Longitude,
            VisitDate = model.VisitDate,
            Note = model.Note,
            Emoji = model.Emoji,
            CreatedAt = DateTime.UtcNow
        };
        _db.Places.Add(place);
        await _db.SaveChangesAsync();

        TempData["Basari"] = "Yer eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("{id:int}/duzenle")]
    public async Task<IActionResult> Edit(int id)
    {
        var place = await _db.Places.FindAsync(id);
        if (place is null)
        {
            return NotFound();
        }

        var model = new PlaceFormViewModel
        {
            Id = place.Id,
            Name = place.Name,
            Latitude = place.Latitude,
            Longitude = place.Longitude,
            VisitDate = place.VisitDate,
            Note = place.Note,
            Emoji = place.Emoji
        };
        return View("Form", model);
    }

    [HttpPost("{id:int}/duzenle")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PlaceFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var place = await _db.Places.FindAsync(id);
        if (place is null)
        {
            return NotFound();
        }

        place.Name = model.Name;
        place.Latitude = model.Latitude;
        place.Longitude = model.Longitude;
        place.VisitDate = model.VisitDate;
        place.Note = model.Note;
        place.Emoji = model.Emoji;

        await _db.SaveChangesAsync();

        TempData["Basari"] = "Yer güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("{id:int}/sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var place = await _db.Places.Include(p => p.Photos).FirstOrDefaultAsync(p => p.Id == id);
        if (place is null)
        {
            return NotFound();
        }

        foreach (var photo in place.Photos)
        {
            _fileUploadService.DeleteFile(photo.FilePath);
        }

        _db.Places.Remove(place);
        await _db.SaveChangesAsync();

        TempData["Basari"] = "Yer silindi.";
        return RedirectToAction(nameof(Index));
    }
}
