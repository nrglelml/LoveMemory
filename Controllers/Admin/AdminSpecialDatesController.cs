using LoveMemory.Data;
using LoveMemory.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoveMemory.Controllers.Admin;

[Authorize(Roles = "Admin")]
[Route("admin/ozel-gunler")]
public class AdminSpecialDatesController : Controller
{
    private readonly AppDbContext _db;

    public AdminSpecialDatesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var specialDates = await _db.SpecialDates.OrderBy(s => s.Date).ToListAsync();
        return View(specialDates);
    }

    [HttpGet("yeni")]
    public IActionResult Create() => View("Form", new SpecialDateFormViewModel());

    [HttpPost("yeni")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SpecialDateFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        _db.SpecialDates.Add(new SpecialDate
        {
            Name = model.Name,
            Date = model.Date,
            RepeatsYearly = model.RepeatsYearly,
            Emoji = model.Emoji
        });
        await _db.SaveChangesAsync();

        TempData["Basari"] = "Özel gün eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("{id:int}/duzenle")]
    public async Task<IActionResult> Edit(int id)
    {
        var specialDate = await _db.SpecialDates.FindAsync(id);
        if (specialDate is null)
        {
            return NotFound();
        }

        return View("Form", new SpecialDateFormViewModel
        {
            Id = specialDate.Id,
            Name = specialDate.Name,
            Date = specialDate.Date,
            RepeatsYearly = specialDate.RepeatsYearly,
            Emoji = specialDate.Emoji
        });
    }

    [HttpPost("{id:int}/duzenle")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SpecialDateFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var specialDate = await _db.SpecialDates.FindAsync(id);
        if (specialDate is null)
        {
            return NotFound();
        }

        specialDate.Name = model.Name;
        specialDate.Date = model.Date;
        specialDate.RepeatsYearly = model.RepeatsYearly;
        specialDate.Emoji = model.Emoji;

        await _db.SaveChangesAsync();

        TempData["Basari"] = "Özel gün güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("{id:int}/sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var specialDate = await _db.SpecialDates.FindAsync(id);
        if (specialDate is null)
        {
            return NotFound();
        }

        _db.SpecialDates.Remove(specialDate);
        await _db.SaveChangesAsync();

        TempData["Basari"] = "Özel gün silindi.";
        return RedirectToAction(nameof(Index));
    }
}
