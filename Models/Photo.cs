namespace LoveMemory.Models;

public class Photo
{
    public int Id { get; set; }
    public int? PlaceId { get; set; }
    public Place? Place { get; set; }
    public string FilePath { get; set; } = string.Empty;
    public string? Caption { get; set; }
    public bool IsPublic { get; set; }
    public int SortOrder { get; set; }
}
