namespace LoveMemory.Models;

public class AdminDashboardViewModel
{
    public string CoupleNames { get; set; } = string.Empty;
    public int? DaysTogether { get; set; }

    public int PlaceCount { get; set; }
    public int PhotoCount { get; set; }
    public int PublicPhotoCount { get; set; }
    public int SongCount { get; set; }
    public int LetterCount { get; set; }
    public int LockedLetterCount { get; set; }
    public int SpecialDateCount { get; set; }

    public List<Place> RecentPlaces { get; set; } = new();
    public List<UpcomingDate> UpcomingDates { get; set; } = new();

    public record UpcomingDate(string Name, string? Emoji, DateOnly Date, int DaysLeft);
}
