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
    // Tek seferde birden fazla 10 MB'lık fotoğraf yüklenebilsin
    private const long MaxFormSize = 200L * 1024 * 1024;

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
    [RequestSizeLimit(MaxFormSize)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxFormSize)]
    public async Task<IActionResult> Create(PlaceFormViewModel model)
    {
        ValidateLocation(model);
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
            Emoji = NormalizeEmoji(model.Emoji),
            CreatedAt = DateTime.UtcNow
        };
        _db.Places.Add(place);
        await _db.SaveChangesAsync();

        var hatalar = await SaveNewPhotosAsync(place.Id, model);
        SetResultMessage("Yer eklendi.", model.NewPhotos.Count, hatalar);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet("{id:int}/duzenle")]
    public async Task<IActionResult> Edit(int id)
    {
        var place = await _db.Places.Include(p => p.Photos).FirstOrDefaultAsync(p => p.Id == id);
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
            Emoji = place.Emoji,
            ExistingPhotos = place.Photos.OrderBy(ph => ph.SortOrder).ToList()
        };
        return View("Form", model);
    }

    [HttpPost("{id:int}/duzenle")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(MaxFormSize)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxFormSize)]
    public async Task<IActionResult> Edit(int id, PlaceFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        var place = await _db.Places.Include(p => p.Photos).FirstOrDefaultAsync(p => p.Id == id);
        if (place is null)
        {
            return NotFound();
        }

        ValidateLocation(model);
        if (!ModelState.IsValid)
        {
            model.ExistingPhotos = place.Photos.OrderBy(ph => ph.SortOrder).ToList();
            return View("Form", model);
        }

        place.Name = model.Name;
        place.Latitude = model.Latitude;
        place.Longitude = model.Longitude;
        place.VisitDate = model.VisitDate;
        place.Note = model.Note;
        place.Emoji = NormalizeEmoji(model.Emoji);

        await _db.SaveChangesAsync();

        var hatalar = await SaveNewPhotosAsync(place.Id, model);
        SetResultMessage("Yer güncellendi.", model.NewPhotos.Count, hatalar);

        return RedirectToAction(nameof(Edit), new { id });
    }

    [HttpPost("{id:int}/fotograf/{photoId:int}/sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePhoto(int id, int photoId)
    {
        var photo = await _db.Photos.FirstOrDefaultAsync(ph => ph.Id == photoId && ph.PlaceId == id);
        if (photo is null)
        {
            return NotFound();
        }

        _fileUploadService.DeleteFile(photo.FilePath);
        _db.Photos.Remove(photo);
        await _db.SaveChangesAsync();

        TempData["Basari"] = "Fotoğraf silindi.";
        return RedirectToAction(nameof(Edit), new { id });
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

    private void ValidateLocation(PlaceFormViewModel model)
    {
        if (model.Latitude == 0 && model.Longitude == 0)
        {
            ModelState.AddModelError(string.Empty, "Haritadan bir konum seçmelisin 📍");
        }
    }

    private static string? NormalizeEmoji(string? emoji)
    {
        var trimmed = emoji?.Trim();
        return string.IsNullOrEmpty(trimmed) ? null : trimmed;
    }

    private async Task<List<string>> SaveNewPhotosAsync(int placeId, PlaceFormViewModel model)
    {
        var hatalar = new List<string>();
        if (model.NewPhotos.Count == 0)
        {
            return hatalar;
        }

        var nextSortOrder = (await _db.Photos.MaxAsync(p => (int?)p.SortOrder)) ?? 0;
        var eklenen = 0;

        foreach (var file in model.NewPhotos)
        {
            try
            {
                var filePath = await _fileUploadService.SavePhotoAsync(file);
                nextSortOrder++;
                _db.Photos.Add(new Photo
                {
                    PlaceId = placeId,
                    FilePath = filePath,
                    IsPublic = model.NewPhotosPublic,
                    SortOrder = nextSortOrder
                });
                eklenen++;
            }
            catch (FileUploadException ex)
            {
                hatalar.Add($"{file.FileName}: {ex.Message}");
            }
        }

        if (eklenen > 0)
        {
            await _db.SaveChangesAsync();
        }

        return hatalar;
    }

    private void SetResultMessage(string basari, int denenenFotoSayisi, List<string> hatalar)
    {
        var yuklenen = denenenFotoSayisi - hatalar.Count;
        TempData["Basari"] = yuklenen > 0 ? $"{basari} {yuklenen} fotoğraf eklendi." : basari;

        if (hatalar.Count > 0)
        {
            TempData["Hata"] = "Bazı fotoğraflar yüklenemedi: " + string.Join(" ", hatalar);
        }
    }
}
