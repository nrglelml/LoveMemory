using LoveMemory.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LoveMemory.Data;

public static class DataSeeder
{
    public static async Task SeedAdminSettingsAsync(AppDbContext db, IConfiguration config)
    {
        if (await db.Settings.AnyAsync())
        {
            return;
        }

        var username = config["AdminSeed:Username"];
        var password = config["AdminSeed:Password"];
        var pin = config["AdminSeed:Pin"];

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(pin))
        {
            throw new InvalidOperationException(
                "Admin bilgileri bulunamadı. Şu komutları çalıştırın: " +
                "dotnet user-secrets set \"AdminSeed:Username\" \"...\", " +
                "dotnet user-secrets set \"AdminSeed:Password\" \"...\", " +
                "dotnet user-secrets set \"AdminSeed:Pin\" \"1234\"");
        }

        var settings = new Settings
        {
            AdminUsername = username,
            SiteTitle = config["AdminSeed:SiteTitle"] ?? "Anı Haritası",
            CoupleNames = config["AdminSeed:CoupleNames"] ?? string.Empty,
            RelationshipStartDate = DateOnly.TryParse(config["AdminSeed:RelationshipStartDate"], out var date)
                ? date
                : DateOnly.FromDateTime(DateTime.Today)
        };

        var hasher = new PasswordHasher<Settings>();
        settings.AdminPasswordHash = hasher.HashPassword(settings, password);
        settings.PinHash = hasher.HashPassword(settings, pin);

        db.Settings.Add(settings);
        await db.SaveChangesAsync();
    }
}
