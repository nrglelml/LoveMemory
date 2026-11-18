using LoveMemory.Data;
using LoveMemory.Models;
using LoveMemory.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoveMemory.Controllers.Admin;

[Authorize(Roles = "Admin")]
[Route("admin/sarkilar")]
public class AdminSongsController : Controller
{
    private readonly AppDbContext _db;
    private readonly FileUploadService _fileUploadService;

    public AdminSongsController(AppDbContext db, FileUploadService fileUploadService)
    {
        _db = db;
        _fileUploadService = fileUploadService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var songs = await _db.Songs.OrderBy(s => s.SortOrder).ToListAsync();
        return View(songs);
    }

    [HttpGet("yeni")]
    public IActionResult Upload() => View(new SongUploadViewModel());

    [HttpPost("yeni")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Upload(SongUploadViewModel model)
    {
        if (model.File is null)
        {
            ModelState.AddModelError(string.Empty, "Bir şarkı dosyası seçmelisin.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        string filePath;
        try
        {
            filePath = await _fileUploadService.SaveSongAsync(model.File!);
        }
        catch (FileUploadException ex)
        {
            TempData["Hata"] = ex.Message;
            return View(model);
        }

        var nextSortOrder = (await _db.Songs.MaxAsync(s => (int?)s.SortOrder)) ?? 0;

        _db.Songs.Add(new Song
        {
            Title = model.Title,
            Artist = model.Artist,
            FilePath = filePath,
            Note = model.Note,
            SortOrder = nextSortOrder + 1
        });
        await _db.SaveChangesAsync();

        TempData["Basari"] = "Şarkı eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("{id:int}/duzenle")]
    public async Task<IActionResult> Edit(int id)
    {
        var song = await _db.Songs.FindAsync(id);
        if (song is null)
        {
            return NotFound();
        }

        return View(new SongEditViewModel
        {
            Id = song.Id,
            Title = song.Title,
            Artist = song.Artist,
            Note = song.Note,
            SortOrder = song.SortOrder
        });
    }

    [HttpPost("{id:int}/duzenle")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SongEditViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var song = await _db.Songs.FindAsync(id);
        if (song is null)
        {
            return NotFound();
        }

        song.Title = model.Title;
        song.Artist = model.Artist;
        song.Note = model.Note;
        song.SortOrder = model.SortOrder;

        await _db.SaveChangesAsync();

        TempData["Basari"] = "Şarkı güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("{id:int}/sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var song = await _db.Songs.FindAsync(id);
        if (song is null)
        {
            return NotFound();
        }

        _fileUploadService.DeleteFile(song.FilePath);
        _db.Songs.Remove(song);
        await _db.SaveChangesAsync();

        TempData["Basari"] = "Şarkı silindi.";
        return RedirectToAction(nameof(Index));
    }
}
