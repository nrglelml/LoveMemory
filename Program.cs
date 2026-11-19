using Microsoft.AspNetCore.Authentication;
using LoveMemory.Data;
using LoveMemory.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 150_000_000; // çoklu fotoğraf/şarkı yüklemeleri için
});

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    // Enlem/boylam gibi ondalık sayılar kültürden bağımsız okunsun (tr-TR'de "." binlik ayırıcı sayılıyordu)
    options.ModelBinderProviders.Insert(0, new InvariantDoubleModelBinderProvider());
});
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddSingleton<PinAttemptLimiter>();
builder.Services.AddSingleton<FileUploadService>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/giris";
        options.ExpireTimeSpan = TimeSpan.FromDays(30);
        options.SlidingExpiration = true;
        options.Events = new CookieAuthenticationEvents
        {
            // Misafir girişi uygulamanın bu çalışmasına bağlı: uygulama yeniden başlayınca PIN tekrar sorulur
            OnValidatePrincipal = async context =>
            {
                var principal = context.Principal;
                if (principal?.IsInRole("Guest") == true
                    && principal.FindFirst(AppInstance.ClaimType)?.Value != AppInstance.Id)
                {
                    context.RejectPrincipal();
                    await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                }
            },
            OnRedirectToLogin = context =>
            {
                if (context.Request.Path.StartsWithSegments("/api"))
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return Task.CompletedTask;
                }

                var loginPath = context.Request.Path.StartsWithSegments("/admin") ? "/admin/giris" : "/giris";
                var returnUrl = Uri.EscapeDataString(context.Request.Path + context.Request.QueryString);
                context.Response.Redirect($"{loginPath}?returnUrl={returnUrl}");
                return Task.CompletedTask;
            },
            OnRedirectToAccessDenied = context =>
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                return Task.CompletedTask;
            }
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await DataSeeder.SeedAdminSettingsAsync(db, app.Configuration);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
