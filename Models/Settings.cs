namespace LoveMemory.Models;

public class Settings
{
    public int Id { get; set; }
    public string PinHash { get; set; } = string.Empty;
    public string AdminUsername { get; set; } = string.Empty;
    public string AdminPasswordHash { get; set; } = string.Empty;
    public string SiteTitle { get; set; } = "Anı Haritası";
    public string CoupleNames { get; set; } = string.Empty;
    public DateOnly RelationshipStartDate { get; set; }
}
