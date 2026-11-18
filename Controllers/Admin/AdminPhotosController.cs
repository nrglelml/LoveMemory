using LoveMemory.Data;
using LoveMemory.Models;
using LoveMemory.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LoveMemory.Controllers.Admin;

[Authorize(Roles = "Admin")]
[Route("admin/fotograflar")]
public class AdminPhotosController : Controller
{
    private readonly AppDbContext _db;
    private readonly FileUploadService _fileUploadService;

    public AdminPhotosController(AppDbContext db, FileUploadService fileUploadService)
    {
        _db = db;
        _fileUploadService = fileUploadService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var photos = await _db.Photos
            .Include(p => p.Place)
            .OrderBy(p => p.SortOrder)
            .ToListAsync();
        return View(photos);
    }

    [HttpGet("yeni")]
    public async Task<IActionResult> Upload()
    {
        await PopulatePlacesAsync();
        return View(new PhotoUploadViewModel());
    }

    [HttpPost("yeni")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Upload(PhotoUploadViewModel model)
    {
        if (model.Files.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "En az bir fotoğraf seçmelisin.");
        }

        if (!ModelState.IsValid)
        {
            await PopulatePlacesAsync();
            return View(model);
        }

        var nextSortOrder = (await _db.Photos.MaxAsync(p => (int?)p.SortOrder)) ?? 0;
        var eklenen = 0;
        var hatalar = new List<string>();

        foreach (var file in model.Files)
        {
            try
            {
                var filePath = await _fileUploadService.SavePhotoAsync(file);
                nextSortOrder++;
                _db.Photos.Add(new Photo
                {
                    PlaceId = model.PlaceId,
                    FilePath = filePath,
                    Caption = model.Caption,
                    IsPublic = model.IsPublic,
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

        if (hatalar.Count > 0)
        {
            TempData["Hata"] = string.Join(" ", hatalar);
        }
        else
        {
            TempData["Basari"] = $"{eklenen} fotoğraf yüklendi.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet("{id:int}/duzenle")]
    public async Task<IActionResult> Edit(int id)
    {
        var photo = await _db.Photos.FindAsync(id);
        if (photo is null)
        {
            return NotFound();
        }

        await PopulatePlacesAsync();
        return View(new PhotoEditViewModel
        {
            Id = photo.Id,
            PlaceId = photo.PlaceId,
            Caption = photo.Caption,
            IsPublic = photo.IsPublic,
            SortOrder = photo.SortOrder
        });
    }

    [HttpPost("{id:int}/duzenle")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PhotoEditViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        var photo = await _db.Photos.FindAsync(id);
        if (photo is null)
        {
            return NotFound();
        }

        photo.PlaceId = model.PlaceId;
        photo.Caption = model.Caption;
        photo.IsPublic = model.IsPublic;
        photo.SortOrder = model.SortOrder;

        await _db.SaveChangesAsync();

        TempData["Basari"] = "Fotoğraf güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("{id:int}/sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var photo = await _db.Photos.FindAsync(id);
        if (photo is null)
        {
            return NotFound();
        }

        _fileUploadService.DeleteFile(photo.FilePath);
        _db.Photos.Remove(photo);
        await _db.SaveChangesAsync();

        TempData["Basari"] = "Fotoğraf silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulatePlacesAsync()
    {
        var places = await _db.Places.OrderBy(p => p.Name).ToListAsync();
        ViewBag.Places = new SelectList(places, "Id", "Name");
    }
}
