using LoveMemory.Data;
using LoveMemory.Models;
using LoveMemory.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LoveMemory.Controllers.Admin;

[Authorize(Roles = "Admin")]
[Route("admin/mektuplar")]
public class AdminLettersController : Controller
{
    private readonly AppDbContext _db;

    public AdminLettersController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var letters = await _db.Letters
            .Include(l => l.SpecialDate)
            .OrderByDescending(l => l.OpenDate)
            .ToListAsync();
        ViewBag.Now = IstanbulClock.Now;
        return View(letters);
    }

    [HttpGet("yeni")]
    public async Task<IActionResult> Create()
    {
        await PopulateSpecialDatesAsync();
        return View("Form", new LetterFormViewModel { OpenDate = IstanbulClock.Now });
    }

    [HttpPost("yeni")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LetterFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateSpecialDatesAsync();
            return View("Form", model);
        }

        _db.Letters.Add(new Letter
        {
            Title = model.Title,
            Content = model.Content,
            OpenDate = model.OpenDate,
            SpecialDateId = model.SpecialDateId,
            CreatedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();

        TempData["Basari"] = "Mektup eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("{id:int}/duzenle")]
    public async Task<IActionResult> Edit(int id)
    {
        var letter = await _db.Letters.FindAsync(id);
        if (letter is null)
        {
            return NotFound();
        }

        await PopulateSpecialDatesAsync();
        return View("Form", new LetterFormViewModel
        {
            Id = letter.Id,
            Title = letter.Title,
            Content = letter.Content,
            OpenDate = letter.OpenDate,
            SpecialDateId = letter.SpecialDateId
        });
    }

    [HttpPost("{id:int}/duzenle")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, LetterFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            await PopulateSpecialDatesAsync();
            return View("Form", model);
        }

        var letter = await _db.Letters.FindAsync(id);
        if (letter is null)
        {
            return NotFound();
        }

        letter.Title = model.Title;
        letter.Content = model.Content;
        letter.OpenDate = model.OpenDate;
        letter.SpecialDateId = model.SpecialDateId;

        await _db.SaveChangesAsync();

        TempData["Basari"] = "Mektup güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("{id:int}/onizleme")]
    public async Task<IActionResult> Preview(int id)
    {
        var letter = await _db.Letters.FindAsync(id);
        if (letter is null)
        {
            return NotFound();
        }

        return View(letter);
    }

    [HttpPost("{id:int}/sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var letter = await _db.Letters.FindAsync(id);
        if (letter is null)
        {
            return NotFound();
        }

        _db.Letters.Remove(letter);
        await _db.SaveChangesAsync();

        TempData["Basari"] = "Mektup silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateSpecialDatesAsync()
    {
        var specialDates = await _db.SpecialDates.OrderBy(s => s.Date).ToListAsync();
        ViewBag.SpecialDates = new SelectList(specialDates, "Id", "Name");
    }
}
