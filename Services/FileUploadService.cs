namespace LoveMemory.Services;

public class FileUploadService
{
    private static readonly Dictionary<string, long> PhotoExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        [".jpg"] = 10 * 1024 * 1024,
        [".jpeg"] = 10 * 1024 * 1024,
        [".png"] = 10 * 1024 * 1024,
        [".webp"] = 10 * 1024 * 1024,
        [".gif"] = 10 * 1024 * 1024,
    };

    private static readonly Dictionary<string, long> SongExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        [".mp3"] = 20 * 1024 * 1024,
        [".m4a"] = 20 * 1024 * 1024,
        [".ogg"] = 20 * 1024 * 1024,
    };

    private readonly string _uploadsRoot;

    public FileUploadService(IWebHostEnvironment env)
    {
        _uploadsRoot = Path.Combine(env.ContentRootPath, "App_Data", "uploads");
    }

    public Task<string> SavePhotoAsync(IFormFile file) => SaveAsync(file, "photos", PhotoExtensions);

    public Task<string> SaveSongAsync(IFormFile file) => SaveAsync(file, "songs", SongExtensions);

    public void DeleteFile(string relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            return;
        }

        var fullPath = Path.Combine(_uploadsRoot, relativePath);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
    }

    private async Task<string> SaveAsync(IFormFile file, string subFolder, Dictionary<string, long> allowedExtensions)
    {
        var ext = Path.GetExtension(file.FileName);
        if (!allowedExtensions.TryGetValue(ext, out var maxSize))
        {
            throw new FileUploadException($"Desteklenmeyen dosya türü: {ext}");
        }

        if (file.Length > maxSize)
        {
            throw new FileUploadException($"Dosya boyutu çok büyük (en fazla {maxSize / 1024 / 1024} MB).");
        }

        var folder = Path.Combine(_uploadsRoot, subFolder);
        Directory.CreateDirectory(folder);

        var fileName = $"{Guid.NewGuid():N}{ext.ToLowerInvariant()}";
        var fullPath = Path.Combine(folder, fileName);

        using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"{subFolder}/{fileName}";
    }
}
