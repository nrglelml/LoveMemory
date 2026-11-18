namespace LoveMemory.Models;

public class Place
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateOnly? VisitDate { get; set; }
    public string? Note { get; set; }
    public string? Emoji { get; set; }
    public DateTime CreatedAt { get; set; }

    public List<Photo> Photos { get; set; } = new();
}
