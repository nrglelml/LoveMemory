namespace LoveMemory.Services;

/// <summary>
/// Uygulamanın bu çalışmasına özel kimlik. Misafir (PIN) girişleri bu kimliği taşır;
/// uygulama yeniden başlatılınca eski girişler geçersiz olur ve PIN tekrar sorulur.
/// </summary>
public static class AppInstance
{
    public const string ClaimType = "app-instance";

    public static readonly string Id = Guid.NewGuid().ToString("N");
}
