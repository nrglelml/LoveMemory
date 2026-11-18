using LoveMemory.Data;
using LoveMemory.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoveMemory.Controllers.Admin;

[Authorize(Roles = "Admin")]
[Route("admin/ayarlar")]
public class AdminSettingsController : Controller
{
    private readonly AppDbContext _db;

    public AdminSettingsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var settings = await _db.Settings.FirstOrDefaultAsync();
        var model = new SettingsViewModel
        {
            SiteTitle = settings?.SiteTitle ?? string.Empty,
            CoupleNames = settings?.CoupleNames ?? string.Empty,
            RelationshipStartDate = settings?.RelationshipStartDate ?? DateOnly.FromDateTime(DateTime.Today)
        };
        return View(model);
    }

    [HttpPost("genel")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Genel(SettingsViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Hata"] = "Genel ayarlar kaydedilemedi, lütfen bilgileri kontrol et.";
            return RedirectToAction(nameof(Index));
        }

        var settings = await _db.Settings.FirstOrDefaultAsync();
        if (settings is null)
        {
            return NotFound();
        }

        settings.SiteTitle = model.SiteTitle;
        settings.CoupleNames = model.CoupleNames;
        settings.RelationshipStartDate = model.RelationshipStartDate;
        await _db.SaveChangesAsync();

        TempData["Basari"] = "Genel ayarlar güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("pin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Pin(ChangePinViewModel model)
    {
        if (!ModelState.IsValid || !model.NewPin.All(char.IsDigit))
        {
            TempData["Hata"] = "PIN 4 haneli rakamlardan oluşmalıdır.";
            return RedirectToAction(nameof(Index));
        }

        var settings = await _db.Settings.FirstOrDefaultAsync();
        if (settings is null)
        {
            return NotFound();
        }

        var hasher = new PasswordHasher<Settings>();
        settings.PinHash = hasher.HashPassword(settings, model.NewPin);
        await _db.SaveChangesAsync();

        TempData["Basari"] = "PIN güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("sifre")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sifre(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Hata"] = "Şifre güncellenemedi, lütfen bilgileri kontrol et.";
            return RedirectToAction(nameof(Index));
        }

        var settings = await _db.Settings.FirstOrDefaultAsync();
        if (settings is null)
        {
            return NotFound();
        }

        var hasher = new PasswordHasher<Settings>();
        var dogruMu = hasher.VerifyHashedPassword(settings, settings.AdminPasswordHash, model.CurrentPassword)
            != PasswordVerificationResult.Failed;

        if (!dogruMu)
        {
            TempData["Hata"] = "Mevcut şifre hatalı.";
            return RedirectToAction(nameof(Index));
        }

        settings.AdminPasswordHash = hasher.HashPassword(settings, model.NewPassword);
        await _db.SaveChangesAsync();

        TempData["Basari"] = "Şifre güncellendi.";
        return RedirectToAction(nameof(Index));
    }
}
