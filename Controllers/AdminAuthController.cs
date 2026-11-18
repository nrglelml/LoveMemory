using System.Security.Claims;
using LoveMemory.Data;
using LoveMemory.Models;
using LoveMemory.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoveMemory.Controllers;

[Route("admin/giris")]
public class AdminAuthController : Controller
{
    private readonly AppDbContext _db;
    private readonly PinAttemptLimiter _limiter;

    public AdminAuthController(AppDbContext db, PinAttemptLimiter limiter)
    {
        _db = db;
        _limiter = limiter;
    }

    [HttpGet("")]
    public IActionResult Index(string? returnUrl = null)
    {
        if (User.IsInRole("Admin"))
        {
            return Redirect(IsLocal(returnUrl) ? returnUrl! : "/admin");
        }

        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Dogrula(
        [FromForm] string kullaniciAdi,
        [FromForm] string sifre,
        [FromForm] string? returnUrl = null)
    {
        var ip = "admin:" + (HttpContext.Connection.RemoteIpAddress?.ToString() ?? "bilinmiyor");

        if (_limiter.IsLockedOut(ip, out var remaining))
        {
            ViewData["ReturnUrl"] = returnUrl;
            ViewData["Error"] = $"Çok fazla yanlış deneme. {Math.Ceiling(remaining.TotalMinutes)} dakika sonra tekrar dene.";
            return View("Index");
        }

        var settings = await _db.Settings.FirstOrDefaultAsync();
        var hasher = new PasswordHasher<Settings>();

        var isValid = settings is not null
            && string.Equals(settings.AdminUsername, kullaniciAdi, StringComparison.Ordinal)
            && !string.IsNullOrEmpty(sifre)
            && hasher.VerifyHashedPassword(settings, settings.AdminPasswordHash, sifre) != PasswordVerificationResult.Failed;

        if (!isValid)
        {
            _limiter.RegisterFailure(ip);
            ViewData["ReturnUrl"] = returnUrl;
            ViewData["Error"] = "Kullanıcı adı veya şifre hatalı.";
            return View("Index");
        }

        _limiter.RegisterSuccess(ip);

        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, settings!.AdminUsername),
            new(ClaimTypes.Role, "Admin")
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = true, ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7) });

        return Redirect(IsLocal(returnUrl) ? returnUrl! : "/admin");
    }

    private bool IsLocal(string? url) => !string.IsNullOrEmpty(url) && Url.IsLocalUrl(url);
}
