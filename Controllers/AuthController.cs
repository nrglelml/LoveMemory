using System.Security.Claims;
using LoveMemory.Data;
using LoveMemory.Models;
using LoveMemory.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoveMemory.Controllers;

[Route("giris")]
public class AuthController : Controller
{
    private readonly AppDbContext _db;
    private readonly PinAttemptLimiter _limiter;

    public AuthController(AppDbContext db, PinAttemptLimiter limiter)
    {
        _db = db;
        _limiter = limiter;
    }

    [HttpGet("")]
    public IActionResult Index(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return Redirect(IsLocal(returnUrl) ? returnUrl! : "/anilar");
        }

        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Dogrula([FromForm] string pin, [FromForm] string? returnUrl = null)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "bilinmiyor";

        if (_limiter.IsLockedOut(ip, out var remaining))
        {
            return Json(new
            {
                success = false,
                message = $"Çok fazla yanlış deneme. {Math.Ceiling(remaining.TotalMinutes)} dakika sonra tekrar dene."
            });
        }

        var settings = await _db.Settings.FirstOrDefaultAsync();
        var hasher = new PasswordHasher<Settings>();

        var isValid = settings is not null
            && !string.IsNullOrEmpty(pin)
            && hasher.VerifyHashedPassword(settings, settings.PinHash, pin) != PasswordVerificationResult.Failed;

        if (!isValid)
        {
            _limiter.RegisterFailure(ip);
            return Json(new { success = false, message = "Yanlış PIN, tekrar dener misin?" });
        }

        _limiter.RegisterSuccess(ip);

        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, "Misafir"),
            new(ClaimTypes.Role, "Guest"),
            new(AppInstance.ClaimType, AppInstance.Id)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            // Kalıcı değil: tarayıcı kapanınca biter. Uygulama yeniden başlayınca da geçersiz olur (Program.cs).
            new AuthenticationProperties { IsPersistent = false, ExpiresUtc = DateTimeOffset.UtcNow.AddHours(12), AllowRefresh = false });

        return Json(new { success = true, redirectUrl = IsLocal(returnUrl) ? returnUrl : "/anilar" });
    }

    [HttpPost("/cikis")]
    [Authorize]
    public async Task<IActionResult> Cikis()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Redirect("/");
    }

    private bool IsLocal(string? url) => !string.IsNullOrEmpty(url) && Url.IsLocalUrl(url);
}
