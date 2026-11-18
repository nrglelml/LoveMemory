namespace LoveMemory.Models;

public class PhotoEditViewModel
{
    public int Id { get; set; }
    public int? PlaceId { get; set; }
    public string? Caption { get; set; }
    public bool IsPublic { get; set; }
    public int SortOrder { get; set; }
}
