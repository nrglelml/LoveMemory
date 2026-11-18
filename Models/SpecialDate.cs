namespace LoveMemory.Models;

public class SpecialDate
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public bool RepeatsYearly { get; set; }
    public string? Emoji { get; set; }

    public List<Letter> Letters { get; set; } = new();
}
