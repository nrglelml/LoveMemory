namespace LoveMemory.Models;

public class PhotoUploadViewModel
{
    public List<IFormFile> Files { get; set; } = new();
    public int? PlaceId { get; set; }
    public bool IsPublic { get; set; }
    public string? Caption { get; set; }
}
