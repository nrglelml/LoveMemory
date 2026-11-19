namespace LoveMemory.Models;

public class HomeIndexViewModel
{
    public string SiteTitle { get; set; } = "Anı Haritası";
    public string CoupleNames { get; set; } = string.Empty;
    public int DaysTogether { get; set; }
    public DateOnly? RelationshipStartDate { get; set; }
    public List<Photo> PublicPhotos { get; set; } = new();
}
